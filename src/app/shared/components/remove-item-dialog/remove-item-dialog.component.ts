import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'os-remove-item-dialog',
  templateUrl: './remove-item-dialog.component.html',
  styleUrls: ['./remove-item-dialog.component.scss'],
})
export class RemoveItemDialogComponent {
  @Input() open = false;
  @Input() itemName = '';
  @Output() confirm = new EventEmitter<string>();
  @Output() cancel = new EventEmitter<void>();

  reason = '';

  onConfirm(): void {
    this.confirm.emit(this.reason.trim());
    this.reason = '';
  }

  onCancel(): void {
    this.cancel.emit();
    this.reason = '';
  }
}
