/** A conversation with the AI planner, as the planner service returns it. */
export interface PlannerThread {
  /** Assistant messages are Markdown. */
  messages: { role: 'user' | 'assistant'; content: string }[];
  /** The proposed plan while it waits for the manager's review. */
  pendingPlan: StaffingPlan | null;
}

/** A staffing plan. Its keys are snake_case, as the planner's Python models name them. */
export interface StaffingPlan {
  assignments: { work_item: string; name: string; month: string; hours: number }[];
  unassigned: { work_item: string; reason: string }[];
  notes: string[];
}

export type ReviewAction = 'approve' | 'revise' | 'reject';
