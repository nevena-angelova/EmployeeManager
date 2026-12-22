import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { marked } from 'marked';
import { Observable } from 'rxjs';

import { PlannerThread, ReviewAction } from './planner.model';
import { PlannerService } from './planner.service';

/** Managers chat with the AI planner and review the staffing plans it proposes. */
@Component({
  selector: 'app-planner',
  styleUrl: './planner.scss',
  templateUrl: './planner.html',
})
export class Planner {
  private readonly plannerService = inject(PlannerService);

  /** The conversation lives on the server; the browser remembers which one is open. */
  protected readonly threadId = signal(localStorage.getItem('planner.threadId') ?? newThreadId());

  protected readonly thread = rxResource({
    params: () => this.threadId(),
    stream: ({ params: id }) => this.plannerService.get(id),
  });
  protected readonly plan = computed(() =>
    this.thread.hasValue() ? this.thread.value().pendingPlan : null,
  );

  protected readonly message = signal('');
  protected readonly feedback = signal('');
  protected readonly busy = signal(false);
  protected readonly error = signal<string | null>(null);

  /** Angular sanitizes the HTML when it's bound with [innerHTML]. */
  protected toHtml(markdown: string): string {
    return marked.parse(markdown, { async: false });
  }

  protected send(): void {
    this.run(this.plannerService.send(this.threadId(), this.message().trim()), () =>
      this.message.set(''),
    );
  }

  protected review(action: ReviewAction): void {
    this.run(this.plannerService.review(this.threadId(), action, this.feedback().trim()), () =>
      this.feedback.set(''),
    );
  }

  protected newConversation(): void {
    this.error.set(null);
    this.threadId.set(newThreadId());
  }

  private run(request: Observable<PlannerThread>, onSuccess: () => void): void {
    this.busy.set(true);
    this.error.set(null);
    request.subscribe({
      next: (thread) => {
        this.thread.set(thread);
        this.busy.set(false);
        onSuccess();
      },
      error: (error: HttpErrorResponse) => {
        this.busy.set(false);
        this.error.set(error.error?.detail ?? 'Something went wrong. Please try again.');
      },
    });
  }
}

function newThreadId(): string {
  const id = crypto.randomUUID();
  localStorage.setItem('planner.threadId', id);
  return id;
}
