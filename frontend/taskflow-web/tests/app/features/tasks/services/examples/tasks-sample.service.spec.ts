import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TasksSampleService } from '../../../../../../src/app/features/tasks/services/examples/tasks-sample.service';

describe('TasksSampleService', () => {
  let service: TasksSampleService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(TasksSampleService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('posts the sample request and returns the created task', () => {
    const request = { title: 'Review API contract', categoryId: 'category-1' };
    const response = { id: 'task-1', ...request };

    service.create(request).subscribe((task) => {
      expect(task).toEqual(response);
    });

    const httpRequest = http.expectOne('/api/samples/tasks');
    expect(httpRequest.request.method).toBe('POST');
    expect(httpRequest.request.body).toEqual(request);
    httpRequest.flush(response);
  });
});
