import { Component, inject } from '@angular/core';
import { lucideHouse, lucideBookMarked, lucideCircleStar, lucideShield, lucideShieldBan } from '@ng-icons/lucide';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { NAV_ITEMS } from '../navigation-items';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AccountService } from '../../../features/account/account-service';

@Component({
  imports: [NgIcon, RouterLink, RouterLinkActive],
  selector: 'app-navbar',
  styleUrl: './navbar.css',
  templateUrl: './navbar.html',
  providers: [
    provideIcons({
      lucideHouse,
      lucideBookMarked,
      lucideCircleStar,
      lucideShieldBan
    })
  ]
})
export class Navbar {
  protected accountService = inject(AccountService);
  private router = inject(Router);
  protected readonly _items = NAV_ITEMS;

  logout() {
    this.accountService.logout();
    this.router.navigateByUrl('/');
  }
}
