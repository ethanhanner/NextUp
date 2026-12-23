import { afterNextRender, Component, ElementRef, inject, output, signal, viewChild, ViewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { GamesService } from '@data-access/game/game-service';
import { GameSearchResult } from '@data-access/game/models/game-search-result';
import { catchError, debounceTime, distinctUntilChanged, of, switchMap } from 'rxjs';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-add-game-dialog',
  styleUrl: './add-game-dialog.scss',
  templateUrl: './add-game-dialog.html',
})
export class AddGameDialog {
  private gamesService = inject(GamesService);
  dialog = viewChild.required<ElementRef<HTMLDialogElement>>('addGameDialog');
  close = output<void>();
  searchControl = new FormControl('', { nonNullable: true });
  selectedPlatformId = signal<number | null>(null);

  readonly games = toSignal(
    this.searchControl.valueChanges.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(term => {
        const searchTerm = term.trim();

        if (!searchTerm) {
          return of([]);
        }

        return this.gamesService.searchGames(searchTerm).pipe(
          catchError(() => of([]))
        );
      })
    ),
    { initialValue: [] as GameSearchResult[] }
  );

  constructor() {
    afterNextRender(() => {
      this.dialog().nativeElement.showModal();
    });
  }

  onClose() {
    this.dialog().nativeElement.close();
  }

  onPlatformChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    this.selectedPlatformId.set(select.value ? Number(select.value) : null);
  }
}
