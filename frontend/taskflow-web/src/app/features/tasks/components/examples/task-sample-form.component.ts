import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  CategorySample,
  CreateTaskSampleRequest,
} from '../../models/examples/task-sample.model';

@Component({
  selector: 'app-task-sample-form',
  imports: [ReactiveFormsModule],
  templateUrl: './task-sample-form.component.html',
})
export class TaskSampleFormComponent {
  @Input() categories: readonly CategorySample[] = [];
  @Output() submitted = new EventEmitter<CreateTaskSampleRequest>();

  readonly form = new FormGroup({
    title: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    categoryId: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitted.emit(this.form.getRawValue());
  }
}
