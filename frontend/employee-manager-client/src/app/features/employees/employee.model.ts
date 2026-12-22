import { Role } from '../../core/auth/auth.model';

/** From least to most senior; the AI Resource Planner's staffing rules use these names. */
export const seniorities = [
  'Junior',
  'Mid-level',
  'Senior',
  'Lead',
  'Principal',
  'Executive',
] as const;
export type Seniority = (typeof seniorities)[number];

/** Hours of planned leave in one month. */
export interface Leave {
  /** `YYYY-MM-DD`, the first day of the month. */
  month: string;
  hours: number;
}

export interface Employee {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  jobTitle: string;
  /** `YYYY-MM-DD`. */
  hireDate: string;
  managerId: string | null;
  managerName: string | null;
  role: Role;
  seniority: Seniority;
  isBillable: boolean;
  skills: string[];
  /** Sorted by month. */
  leave: Leave[];
}

/** Body of `PUT /api/employees/{id}`. */
export interface EmployeeUpdate {
  firstName: string;
  lastName: string;
  email: string;
  jobTitle: string;
  /** `YYYY-MM-DD`. */
  hireDate: string;
  managerId: string | null;
  role: Role;
  seniority: Seniority;
  isBillable: boolean;
  skills: string[];
  leave: Leave[];
}

/** Body of `POST /api/employees`: also sets the new account's password. */
export interface EmployeeCreate extends EmployeeUpdate {
  password: string;
}
