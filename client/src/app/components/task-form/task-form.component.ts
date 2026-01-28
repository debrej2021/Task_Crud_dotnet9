import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { TaskService } from '../../services/task.service';
import { Task, TaskStatus, Priority } from '../../models/task.model';

@Component({
  selector: 'app-task-form',
  templateUrl: './task-form.component.html',
  styleUrls: ['./task-form.component.css']
})
export class TaskFormComponent implements OnInit {
  @Input() task: Task | null = null;
  @Output() close = new EventEmitter<void>();

  taskForm: FormGroup;
  loading = false;
  error = '';

  TaskStatus = TaskStatus;
  Priority = Priority;

  constructor(
    private fb: FormBuilder,
    private taskService: TaskService
  ) {
    this.taskForm = this.fb.group({
      title: ['', Validators.required],
      description: [''],
      status: [TaskStatus.Pending, Validators.required],
      priority: [Priority.Medium, Validators.required],
      dueDate: ['', Validators.required] // Made mandatory
    });
  }

  ngOnInit(): void {
    if (this.task) {
      this.taskForm.patchValue({
        title: this.task.title,
        description: this.task.description,
        status: this.task.status,
        priority: this.task.priority,
        dueDate: this.task.dueDate ? new Date(this.task.dueDate).toISOString().substring(0, 16) : ''
      });
    }
  }

  onSubmit(): void {
    if (this.taskForm.invalid) {
      return;
    }

    this.loading = true;
    this.error = '';

    const formValue = this.taskForm.value;
    const taskData = {
      ...formValue,
      dueDate: formValue.dueDate || undefined
    };

    if (this.task) {
      // Update existing task
      this.taskService.updateTask(this.task.id, taskData).subscribe({
        next: () => {
          this.close.emit();
        },
        error: (err) => {
          this.error = err.error?.message || 'Failed to update task';
          this.loading = false;
        }
      });
    } else {
      // Create new task
      this.taskService.createTask(taskData).subscribe({
        next: () => {
          this.close.emit();
        },
        error: (err) => {
          this.error = err.error?.message || 'Failed to create task';
          this.loading = false;
        }
      });
    }
  }

  onCancel(): void {
    this.close.emit();
  }

  getStatusKeys() {
    return Object.keys(TaskStatus).filter(k => !isNaN(Number(k))).map(k => Number(k));
  }

  getPriorityKeys() {
    return Object.keys(Priority).filter(k => !isNaN(Number(k))).map(k => Number(k));
  }

  getStatusLabel(status: number): string {
    return TaskStatus[status];
  }

  getPriorityLabel(priority: number): string {
    return Priority[priority];
  }
}

