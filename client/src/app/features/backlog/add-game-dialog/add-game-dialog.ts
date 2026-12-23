import { DatePipe, SlicePipe } from '@angular/common';
import { afterNextRender, Component, ElementRef, inject, output, signal, viewChild, ViewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { GamesService } from '@data-access/game/game-service';
import { GameSearchResult } from '@data-access/game/models/game-search-result';
import { catchError, debounceTime, distinctUntilChanged, finalize, of, switchMap, tap } from 'rxjs';

@Component({
  imports: [DatePipe, SlicePipe, ReactiveFormsModule],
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
  isSearching = signal(false);

  readonly games = toSignal(
    this.searchControl.valueChanges.pipe(
      tap(term => {
        this.isSearching.set(!!term.trim());
      }),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(term => {
        const searchTerm = term.trim();

        if (!searchTerm) {
          this.isSearching.set(false);
          return of([]);
        }

        this.isSearching.set(true);

        return this.gamesService.searchGames(searchTerm).pipe(
          catchError(() => of([])),
          finalize(() => this.isSearching.set(false))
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
