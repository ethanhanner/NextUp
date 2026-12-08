import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { lucideHouse, lucideBookMarked, lucideCircleStar, lucideShieldBan } from '@ng-icons/lucide';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { NAV_ITEMS } from '../navigation-items';
import { AccountService } from '@features/account/account-service';

@Component({
  imports: [RouterLink, RouterLinkActive, NgIcon],
  selector: 'app-mobile-navbar',
  styleUrl: './mobile-navbar.css',
  templateUrl: './mobile-navbar.html',
  providers: [
    provideIcons({
      lucideHouse,
      lucideBookMarked,
      lucideCircleStar,
      lucideShieldBan
    })
  ]
})
export class MobileNavbar {
  protected accountService = inject(AccountService);
  protected readonly _items = NAV_ITEMS;
}
