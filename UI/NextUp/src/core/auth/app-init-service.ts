import { inject, Injectable } from "@angular/core";
import { AccountService } from "@features/account/account-service";

@Injectable({
    providedIn: 'root'
})
export class AppInitService {
    private accountService = inject(AccountService);

    initialize() {
        return this.accountService.refreshToken();
    }
}