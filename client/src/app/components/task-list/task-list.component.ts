import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TaskService } from '../../services/task.service';
import { AuthService } from '../../services/auth.service';
import { ToastService } from '../../services/toast.service';
import { Task, TaskFilter, TaskStatus, Priority } from '../../models/task.model';
import { ConfirmationDialogComponent, ConfirmationDialogData } from '../confirmation-dialog/confirmation-dialog.component';

@Component({
  selector: 'app-task-list',
  templateUrl: './task-list.component.html',
  styleUrls: ['./task-list.component.css']
})
export class TaskListComponent implements OnInit {
  tasks: Task[] = [];
  loading = false;
  error = '';
  
  filter: TaskFilter = {
    pageNumber: 1,
    pageSize: 10
  };

  totalCount = 0;
  totalPages = 0;

  TaskStatus = TaskStatus;
  Priority = Priority;

  searchTerm = '';
  selectedStatus: TaskStatus | undefined;
  selectedPriority: Priority | undefined;

  showTaskForm = false;
  editingTask: Task | null = null;
  showDeleteDialog = false;
  taskToDelete: string | null = null;
  showLogoutDialog = false;

  constructor(
    private taskService: TaskService,
    private authService: AuthService,
    private router: Router,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.loading = true;
    this.error = '';

    this.filter.searchTerm = this.searchTerm || undefined;
    this.filter.status = this.selectedStatus;
    this.filter.priority = this.selectedPriority;

    this.taskService.getTasks(this.filter).subscribe({
      next: (result) => {
        this.tasks = result.items;
        this.totalCount = result.totalCount;
        this.totalPages = result.totalPages;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load tasks';
        this.loading = false;
      }
    });
  }

  onSearch(): void {
    this.filter.pageNumber = 1;
    this.loadTasks();
  }

  onStatusChange(): void {
    this.filter.pageNumber = 1;
    this.loadTasks();
  }

  onPriorityChange(): void {
    this.filter.pageNumber = 1;
    this.loadTasks();
  }

  previousPage(): void {
    if (this.filter.pageNumber > 1) {
      this.filter.pageNumber--;
      this.loadTasks();
    }
  }

  nextPage(): void {
    if (this.filter.pageNumber < this.totalPages) {
      this.filter.pageNumber++;
      this.loadTasks();
    }
  }

  deleteTask(id: string): void {
    this.taskToDelete = id;
    this.showDeleteDialog = true;
  }

  onDeleteConfirm(result: boolean): void {
    this.showDeleteDialog = false;
    
    if (result && this.taskToDelete) {
      this.taskService.deleteTask(this.taskToDelete).subscribe({
        next: () => {
          this.toastService.success('Task deleted successfully');
          this.loadTasks();
        },
        error: (err) => {
          const errorMessage = err.error?.message || 'Failed to delete task';
          this.toastService.error(errorMessage);
        }
      });
    }
    
    this.taskToDelete = null;
  }

  editTask(task: Task): void {
    this.editingTask = task;
    this.showTaskForm = true;
  }

  openNewTaskForm(): void {
    this.editingTask = null;
    this.showTaskForm = true;
  }

  closeTaskForm(): void {
    this.showTaskForm = false;
    this.editingTask = null;
    this.loadTasks();
  }

  logout(): void {
    this.showLogoutDialog = true;
  }

  onLogoutConfirm(result: boolean): void {
    this.showLogoutDialog = false;
    
    if (result) {
      this.authService.logout();
      this.router.navigate(['/login']);
    }
  }

  getStatusLabel(status: TaskStatus): string {
    return TaskStatus[status];
  }

  getPriorityLabel(priority: Priority): string {
    return Priority[priority];
  }

  getStatusClass(status: TaskStatus): string {
    const statusMap: { [key: number]: string } = {
      [TaskStatus.Pending]: 'status-pending',
      [TaskStatus.InProgress]: 'status-inprogress',
      [TaskStatus.Completed]: 'status-completed',
      [TaskStatus.Cancelled]: 'status-cancelled'
    };
    return statusMap[status] || '';
  }

  getPriorityClass(priority: Priority): string {
    const priorityMap: { [key: number]: string } = {
      [Priority.Low]: 'priority-low',
      [Priority.Medium]: 'priority-medium',
      [Priority.High]: 'priority-high',
      [Priority.Critical]: 'priority-critical'
    };
    return priorityMap[priority] || '';
  }
}

