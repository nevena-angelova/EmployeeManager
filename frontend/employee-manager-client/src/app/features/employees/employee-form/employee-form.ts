import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, input, output, signal } from '@angular/core';
import {
  FormControl,
  FormGroup,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Observable } from 'rxjs';

import { Role } from '../../../core/auth/auth.model';
import { Employee, EmployeeUpdate, Leave, Seniority, seniorities } from '../employee.model';
import { EmployeesService } from '../employees.service';

type FieldName =
  | 'firstName'
  | 'lastName'
  | 'email'
  | 'jobTitle'
  | 'hireDate'
  | 'managerId'
  | 'role'
  | 'password'
  | 'seniority'
  | 'isBillable'
  | 'skills'
  | 'leave';

const fieldNames: readonly FieldName[] = [
  'firstName',
  'lastName',
  'email',
  'jobTitle',
  'hireDate',
  'managerId',
  'role',
  'password',
  'seniority',
  'isBillable',
  'skills',
  'leave',
];

const requiredMessages: Partial<Record<FieldName, string>> = {
  firstName: 'Enter a first name.',
  lastName: 'Enter a last name.',
  email: 'Enter a valid email address.',
  jobTitle: 'Enter a job title.',
  hireDate: 'Enter a hire date.',
  password: 'Enter a password.',
  leave: 'Enter a month and at least 0.5 hours for each month of leave, or remove it.',
};

interface LeaveControls {
  /** `YYYY-MM`, from a month input. */
  month: FormControl<string>;
  hours: FormControl<number | null>;
}

/**
 * Form that creates an employee (with their sign-in account) or edits one.
 * The host supplies the heading: the Employees page shows it in its Add dialog, the profile page inline.
 */
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-employee-form',
  styleUrl: './employee-form.scss',
  templateUrl: './employee-form.html',
})
export class EmployeeForm implements OnInit {
  private readonly employeesService = inject(EmployeesService);

  /** The employee being edited, or null to create one. */
  readonly employee = input<Employee | null>(null);
  /** Everyone who can be picked as manager (the employee being edited is left out). */
  readonly employees = input<Employee[]>([]);

  readonly saved = output<Employee>();
  readonly cancelled = output<void>();

  protected readonly roles: readonly Role[] = ['Employee', 'Manager', 'Admin'];
  protected readonly seniorities = seniorities;
  protected readonly isEdit = computed(() => this.employee() !== null);
  protected readonly managerOptions = computed(() =>
    this.employees().filter((e) => e.id !== this.employee()?.id),
  );

  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    jobTitle: ['', Validators.required],
    hireDate: [today(), Validators.required],
    /** '' means no manager (top level). */
    managerId: [''],
    role: ['Employee' as Role, Validators.required],
    password: ['', Validators.required],
    seniority: ['Mid-level' as Seniority, Validators.required],
    isBillable: [true],
    /** One skill per line, as typed: skills can contain commas, e.g. "Payment integrations (Stripe, Adyen)". */
    skills: [''],
    leave: this.fb.array<FormGroup<LeaveControls>>([]),
  });
  protected readonly submitting = signal(false);
  protected readonly serverErrors = signal<Partial<Record<FieldName, string>>>({});
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    const employee = this.employee();
    if (employee) {
      this.form.patchValue({
        ...employee,
        managerId: employee.managerId ?? '',
        skills: employee.skills.join('\n'),
        leave: [],
      });
      employee.leave.forEach((leave) => this.addLeave(leave));
      // Passwords are only set when the account is created.
      this.form.controls.password.disable();
    }
  }

  protected addLeave(leave?: Leave): void {
    this.form.controls.leave.push(
      this.fb.group({
        // The month input uses `YYYY-MM`.
        month: [leave?.month.slice(0, 7) ?? '', Validators.required],
        hours: [
          leave?.hours ?? (null as number | null),
          [Validators.required, Validators.min(0.5)],
        ],
      }),
    );
  }

  protected removeLeave(index: number): void {
    this.form.controls.leave.removeAt(index);
  }

  /** The message to show under a field: a failed check, else what the API said. */
  protected fieldError(name: FieldName): string | null {
    const control = this.form.controls[name];
    if (control.touched && control.invalid) {
      return requiredMessages[name] ?? 'This field is required.';
    }
    return this.serverErrors()[name] ?? null;
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    const { password, managerId, skills, leave, ...rest } = this.form.getRawValue();
    const body: EmployeeUpdate = {
      ...rest,
      managerId: managerId || null,
      skills: skills
        .split('\n')
        .map((skill) => skill.trim())
        .filter((skill) => skill !== ''),
      leave: leave.map(({ month, hours }) => ({ month: `${month}-01`, hours: hours ?? 0 })),
    };
    const employee = this.employee();
    const request: Observable<Employee> = employee
      ? this.employeesService.update(employee.id, body)
      : this.employeesService.create({ ...body, password });

    this.submitting.set(true);
    this.serverErrors.set({});
    this.error.set(null);

    request.subscribe({
      next: (result) => {
        this.submitting.set(false);
        this.saved.emit(result);
      },
      error: (error: unknown) => {
        this.submitting.set(false);
        this.showErrors(error);
      },
    });
  }

  protected cancel(): void {
    this.cancelled.emit();
  }

  /** Puts 400 validation errors under their fields; anything else becomes a form-level message. */
  private showErrors(error: unknown): void {
    const errors =
      error instanceof HttpErrorResponse && error.status === 400
        ? (error.error?.errors as Record<string, string[]> | undefined)
        : undefined;
    if (!errors) {
      this.error.set(
        error instanceof HttpErrorResponse && error.status === 404
          ? 'This employee no longer exists.'
          : "Couldn't save the employee. Please try again.",
      );
      return;
    }

    const fields: Partial<Record<FieldName, string>> = {};
    const other: string[] = [];
    for (const [key, messages] of Object.entries(errors)) {
      const name = toFieldName(key);
      if (name && this.form.controls[name].enabled) {
        fields[name] = messages.join(' ');
      } else {
        other.push(...messages);
      }
    }
    this.serverErrors.set(fields);
    this.error.set(other.length ? other.join(' ') : null);
  }
}

/** Maps an API error key (`email`, `Email`, `$.email`, `request.Email`) to a form field. */
function toFieldName(key: string): FieldName | null {
  const last = key.split('.').pop() ?? '';
  const name = last.charAt(0).toLowerCase() + last.slice(1);
  return (fieldNames as readonly string[]).includes(name) ? (name as FieldName) : null;
}

/** Today's local date as `YYYY-MM-DD`. */
function today(): string {
  const now = new Date();
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`;
}
