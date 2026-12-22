import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Observable, of, throwError } from 'rxjs';

import { Planner } from './planner';
import { PlannerThread, StaffingPlan } from './planner.model';
import { PlannerService } from './planner.service';

const plan: StaffingPlan = {
  assignments: [{ work_item: 'Sales charts', name: 'Chloe Dubois', month: '2027-02', hours: 40 }],
  unassigned: [],
  notes: [],
};

const answered: PlannerThread = {
  messages: [
    { role: 'user', content: 'Who has Angular experience?' },
    { role: 'assistant', content: '**Chloe Dubois** and Priya Raman.' },
  ],
  pendingPlan: null,
};

describe('Planner', () => {
  let fixture: ComponentFixture<Planner>;
  let element: HTMLElement;
  let service: {
    get: ReturnType<typeof vi.fn>;
    send: ReturnType<typeof vi.fn>;
    review: ReturnType<typeof vi.fn>;
  };

  async function render(thread: () => Observable<PlannerThread>): Promise<void> {
    service = {
      get: vi.fn(thread),
      send: vi.fn(() => of(answered)),
      review: vi.fn(() => of(answered)),
    };
    TestBed.configureTestingModule({
      imports: [Planner],
      providers: [{ provide: PlannerService, useValue: service }],
    });
    fixture = TestBed.createComponent(Planner);
    await fixture.whenStable();
    element = fixture.nativeElement as HTMLElement;
  }

  function button(label: string): HTMLButtonElement {
    return [...element.querySelectorAll('button')].find((b) => b.textContent?.trim() === label)!;
  }

  async function type(label: string, value: string): Promise<void> {
    const textarea = element.querySelector<HTMLTextAreaElement>(`textarea[aria-label="${label}"]`)!;
    textarea.value = value;
    textarea.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  const threadId = () => localStorage.getItem('planner.threadId');

  beforeEach(() => localStorage.clear());

  it('shows the conversation with the answers as Markdown', async () => {
    await render(() => of(answered));

    expect(service.get).toHaveBeenCalledWith(threadId());
    expect(element.querySelector('.user')?.textContent).toBe('Who has Angular experience?');
    expect(element.querySelector('.assistant strong')?.textContent).toBe('Chloe Dubois');
  });

  it('sends a message', async () => {
    await render(() => of({ messages: [], pendingPlan: null }));
    expect(button('Send').disabled).toBe(true);

    await type('Message', ' Who has Angular experience? ');
    button('Send').click();
    await fixture.whenStable();

    expect(service.send).toHaveBeenCalledWith(threadId(), 'Who has Angular experience?');
    expect(element.querySelectorAll('.conversation li')).toHaveLength(2);
  });

  it('shows a waiting plan and reviews it', async () => {
    await render(() => of({ ...answered, pendingPlan: plan }));

    const cells = [...element.querySelectorAll('tbody td')].map((td) => td.textContent?.trim());
    expect(cells).toEqual(['2027-02', 'Chloe Dubois', '40', 'Sales charts']);
    expect(button('Revise').disabled).toBe(true);

    await type('Feedback', 'Give the charts to Priya');
    button('Revise').click();
    expect(service.review).toHaveBeenCalledWith(threadId(), 'revise', 'Give the charts to Priya');
  });

  it("shows the planner's error", async () => {
    await render(() => of({ ...answered, pendingPlan: plan }));
    service.review.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 503,
            error: { detail: "The AI planner isn't running." },
          }),
      ),
    );

    button('Approve').click();
    await fixture.whenStable();

    expect(element.querySelector('.error')?.textContent).toContain("isn't running");
  });

  it('starts a new conversation', async () => {
    await render(() => of(answered));
    const first = threadId();

    button('New conversation').click();
    await fixture.whenStable();

    expect(threadId()).not.toBe(first);
    expect(service.get).toHaveBeenLastCalledWith(threadId());
  });
});
