import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Task, CreateTask, UpdateTask, TaskFilter, PagedResult } from '../models/task.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private readonly API_URL = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getTasks(filter: TaskFilter): Observable<PagedResult<Task>> {
    let params = new HttpParams()
      .set('pageNumber', filter.pageNumber.toString())
      .set('pageSize', filter.pageSize.toString());

    if (filter.status !== undefined) {
      params = params.set('status', filter.status.toString());
    }
    if (filter.priority !== undefined) {
      params = params.set('priority', filter.priority.toString());
    }
    if (filter.searchTerm) {
      params = params.set('searchTerm', filter.searchTerm);
    }
    if (filter.dueDateFrom) {
      params = params.set('dueDateFrom', filter.dueDateFrom);
    }
    if (filter.dueDateTo) {
      params = params.set('dueDateTo', filter.dueDateTo);
    }

    return this.http.get<PagedResult<Task>>(`${this.API_URL}/tasks`, { params });
  }

  getTask(id: string): Observable<Task> {
    return this.http.get<Task>(`${this.API_URL}/tasks/${id}`);
  }

  createTask(task: CreateTask): Observable<Task> {
    return this.http.post<Task>(`${this.API_URL}/tasks`, task);
  }

  updateTask(id: string, task: UpdateTask): Observable<Task> {
    return this.http.put<Task>(`${this.API_URL}/tasks/${id}`, task);
  }

  deleteTask(id: string): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/tasks/${id}`);
  }
}


