import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { SidebarComponent } from './components/sidebar/sidebar.component';
import { HeaderComponent } from './components/header/header.component';
import { RemoveItemDialogComponent } from './components/remove-item-dialog/remove-item-dialog.component';

const components = [
  SidebarComponent,
  HeaderComponent,
  RemoveItemDialogComponent,
];

@NgModule({
  declarations: [...components],
  imports: [CommonModule, FormsModule, RouterModule],
  exports: [...components],
})
export class SharedModule {}
