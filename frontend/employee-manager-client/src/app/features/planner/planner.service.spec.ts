import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { environment } from '../../../environments/environment';
import { PlannerService } from './planner.service';

describe('PlannerService', () => {
  let service: PlannerService;
  let http: HttpTestingController;
  const url = `${environment.apiUrl}/planner/threads/t1`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(PlannerService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets a conversation', () => {
    service.get('t1').subscribe();

    const req = http.expectOne(url);
    expect(req.request.method).toBe('GET');
    req.flush({ messages: [], pendingPlan: null });
  });

  it('sends a message', () => {
    service.send('t1', 'Who has Angular experience?').subscribe();

    const req = http.expectOne(`${url}/messages`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ message: 'Who has Angular experience?' });
    req.flush({ messages: [], pendingPlan: null });
  });

  it('reviews the plan', () => {
    service.review('t1', 'revise', 'Give the invoices to Hannah').subscribe();

    const req = http.expectOne(`${url}/review`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ action: 'revise', feedback: 'Give the invoices to Hannah' });
    req.flush({ messages: [], pendingPlan: null });
  });
});
