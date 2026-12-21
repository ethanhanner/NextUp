import { Component, ElementRef, HostListener, inject, signal, viewChildren } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '@core/auth/auth-service';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-main-layout',
  styleUrl: './main-layout.scss',
  templateUrl: './main-layout.html',
})
export class MainLayout {
  protected authService = inject(AuthService);
  private router = inject(Router);
  isUserMenuOpen = signal(false);
  userMenuWrappers = viewChildren<ElementRef<HTMLElement>>('userMenuWrapper');

  toggleUserMenu(): void {
    this.isUserMenuOpen.update(open => !open);
  }

  closeUserMenu(): void {
    this.isUserMenuOpen.set(false);
  }
  
  logout() {
    this.authService.logout().subscribe({
      next: () => {
        this.router.navigateByUrl('/', {
          onSameUrlNavigation: 'reload',
          replaceUrl: true
        });
      },
      error: (error) => {
        console.error('Logout failed: ', error);
      }
    })
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const clickedInsideMenu = this.userMenuWrappers().some(
      wrapper => wrapper.nativeElement.contains(event.target as Node)
    );

    if (!clickedInsideMenu) {
      this.closeUserMenu();
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    this.closeUserMenu();
  }
}
