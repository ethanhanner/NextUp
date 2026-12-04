import { Component, inject } from '@angular/core';
import { AccountService } from '../account/account-service';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {
  protected accountService = inject(AccountService);

}
