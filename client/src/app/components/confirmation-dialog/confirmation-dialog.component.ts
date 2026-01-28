import { Component, EventEmitter, Input, Output } from '@angular/core';

export interface ConfirmationDialogData {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  type?: 'warning' | 'danger' | 'info';
}

@Component({
  selector: 'app-confirmation-dialog',
  templateUrl: './confirmation-dialog.component.html',
  styleUrls: ['./confirmation-dialog.component.css']
})
export class ConfirmationDialogComponent {
  @Input() show = false;
  @Input() data: ConfirmationDialogData = {
    title: 'Confirm',
    message: 'Are you sure?',
    confirmText: 'Confirm',
    cancelText: 'Cancel',
    type: 'info'
  };
  
  @Output() confirm = new EventEmitter<boolean>();
  @Output() close = new EventEmitter<void>();

  onConfirm(): void {
    this.confirm.emit(true);
    this.show = false;
  }

  onCancel(): void {
    this.confirm.emit(false);
    this.show = false;
  }

  onBackdropClick(event: Event): void {
    if (event.target === event.currentTarget) {
      this.close.emit();
      this.show = false;
    }
  }

  getIcon(): string {
    switch (this.data.type) {
      case 'warning':
        return '⚠️';
      case 'danger':
        return '🗑️';
      case 'info':
      default:
        return 'ℹ️';
    }
  }

  getIconClass(): string {
    return this.data.type || 'info';
  }

  getConfirmButtonClass(): string {
    return this.data.type || 'info';
  }
}
