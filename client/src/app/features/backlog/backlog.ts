import { Component, signal } from '@angular/core';
import { AddGameDialog } from './add-game-dialog/add-game-dialog';

@Component({
  imports: [AddGameDialog],
  selector: 'app-backlog',
  styleUrl: './backlog.scss',
  templateUrl: './backlog.html',
})
export class Backlog {
  showAddGameDialog = signal(false);

  openAddGameDialog() {
    this.showAddGameDialog.set(true);
  }

  closeAddGameDialog() {
    this.showAddGameDialog.set(false);
  }
}
