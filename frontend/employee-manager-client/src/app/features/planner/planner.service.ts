import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from '../../core/services/api.service';
import { PlannerThread, ReviewAction } from './planner.model';

/** The AI Resource Planner, through `/api/planner` (Managers only). */
@Injectable({ providedIn: 'root' })
export class PlannerService {
  private readonly api = inject(ApiService);

  get(threadId: string): Observable<PlannerThread> {
    return this.api.get<PlannerThread>(`planner/threads/${threadId}`);
  }

  /** Sends a question or client requirements. Planning can take a few minutes. */
  send(threadId: string, message: string): Observable<PlannerThread> {
    return this.api.post<PlannerThread>(`planner/threads/${threadId}/messages`, { message });
  }

  review(threadId: string, action: ReviewAction, feedback: string): Observable<PlannerThread> {
    return this.api.post<PlannerThread>(`planner/threads/${threadId}/review`, { action, feedback });
  }
}
