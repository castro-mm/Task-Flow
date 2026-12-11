import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateTaskSampleRequest, TaskSample } from '../../models/examples/task-sample.model';

@Injectable({ providedIn: 'root' })
export class TasksSampleService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = '/api/samples/tasks';

  create(request: CreateTaskSampleRequest): Observable<TaskSample> {
    return this.http.post<TaskSample>(this.endpoint, request);
  }
}
