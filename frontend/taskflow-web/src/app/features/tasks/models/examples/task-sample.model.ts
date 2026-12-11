export interface TaskSample {
  id: string;
  title: string;
  categoryId: string;
}

export interface CreateTaskSampleRequest {
  title: string;
  categoryId: string;
}

export interface CategorySample {
  id: string;
  name: string;
}
