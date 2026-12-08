import { computed, inject, Injectable, signal } from "@angular/core";
import { tap } from "rxjs";
import { LoginRequest, RegisterRequest } from "./models/requests";
import { ApiClientService } from "@core/http/api-client-service";
import { ApiEndpoints } from "@core/http/endpoints";
import { User } from "@core/models/user";

@Injectable({
    providedIn: 'root'
})
export class AccountService {
    private api = inject(ApiClientService);
    private refreshTimer?: ReturnType<typeof setInterval>;
    currentUser = signal<User | null>(null);

    readonly isLoggedIn = computed(() => !!this.currentUser());
    readonly isAdmin = computed(() => this.currentUser()?.roles.includes('Admin') ?? false);
    readonly isModerator = computed(() => this.currentUser()?.roles.includes('Moderator') ?? false);
    
    register(request: RegisterRequest) {
        return this.api.post<RegisterRequest, User>(ApiEndpoints.account.register, request).pipe(
            tap(user => {
                if (user) {
                    this.setCurrentUser(user);
                    this.startTokenRefreshInterval();
                }
            })
        );
    }

    login(request: LoginRequest) {
        return this.api.post<LoginRequest, User>(ApiEndpoints.account.login, request).pipe(
            tap(user => {
                if (user) {
                    this.setCurrentUser(user);
                    this.startTokenRefreshInterval();
                }
            })
        );
    }

    logout() {
        this.api.post<{}, {}>(ApiEndpoints.account.logout, {}).subscribe({
            next: () => {
                this.currentUser.set(null);
                this.stopTokenRefreshInterval();
            }
        });
    }

    setCurrentUser(user: User) {
        user.roles = this.getRolesFromToken(user);
        this.currentUser.set(user);
    }

    refreshToken() {
        return this.api.post<{}, User>(ApiEndpoints.account.refreshToken, {}).pipe(
            tap(user => {
                if (user) {
                    this.setCurrentUser(user);
                    this.startTokenRefreshInterval();
                }
            })
        );
    }

    startTokenRefreshInterval() {
        if (this.refreshTimer) return;

        this.refreshTimer = setInterval(() => {
            this.api.post<{}, User>(ApiEndpoints.account.refreshToken, {}).subscribe({
                next: user => {
                    this.setCurrentUser(user);
                },
                error: () => {
                    this.logout();
                }
            })
        }, 5 * 60 * 1000);
    }
    
    stopTokenRefreshInterval() {
        if (this.refreshTimer) {
            clearInterval(this.refreshTimer);
            this.refreshTimer = undefined;
        }
    }

    private getRolesFromToken(user: User): string[] {
        const payload = user.token.split('.')[1];
        const decoded = atob(payload);
        const jsonPayload = JSON.parse(decoded);
        return Array.isArray(jsonPayload.role) ? jsonPayload.role : [jsonPayload.role];
    }
}
