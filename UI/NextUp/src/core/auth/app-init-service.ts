import { inject, Injectable } from "@angular/core";
import { AccountService } from "../../features/account/account-service";
import { tap } from "rxjs";

@Injectable({
    providedIn: 'root'
})
export class AppInitService {
    private accountService = inject(AccountService);

    initialize() {
        return this.accountService.refreshToken().pipe(
            tap(user => {
                if (user) {
                    this.accountService.setCurrentUser(user);
                    this.accountService.startTokenRefreshInterval();
                }
            })
        );
    }
}