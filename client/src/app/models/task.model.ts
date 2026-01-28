export enum TaskStatus {
  Pending = 0,
  InProgress = 1,
  Completed = 2,
  Cancelled = 3
}

export enum Priority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3
}

export interface Task {
  id: string;
  title: string;
  description: string;
  status: TaskStatus;
  priority: Priority;
  dueDate: string; // Mandatory field
  createdAt: string;
  updatedAt: string;
}

export interface CreateTask {
  title: string;
  description: string;
  status: TaskStatus;
  priority: Priority;
  dueDate: string; // Mandatory field
}

export interface UpdateTask {
  title?: string;
  description?: string;
  status?: TaskStatus;
  priority?: Priority;
  dueDate?: string;
}

export interface TaskFilter {
  status?: TaskStatus;
  priority?: Priority;
  dueDateFrom?: string;
  dueDateTo?: string;
  searchTerm?: string;
  pageNumber: number;
  pageSize: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

