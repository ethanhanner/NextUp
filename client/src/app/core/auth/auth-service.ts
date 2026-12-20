import { computed, inject, Injectable, signal } from "@angular/core";
import { ApiClientService } from "@core/http/api-client-service";
import { User } from "@core/models/user";
import { LoginRequest, RegisterRequest } from "./requests";
import { ApiEndpoints } from "@core/http/endpoints";
import { tap } from "rxjs";

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private api = inject(ApiClientService);
    private refreshTimer?: ReturnType<typeof setInterval>;
    currentUser = signal<User | null>(null);

    readonly isLoggedIn = computed(() => !!this.currentUser());
    readonly isAdmin = computed(() => this.currentUser()?.roles.includes('Admin') ?? false);
    readonly isModerator = computed(() => this.currentUser()?.roles.includes('Moderator') ?? false);

    login(request: LoginRequest) {
        return this.api.post<LoginRequest, User>(ApiEndpoints.auth.login, request).pipe(
            tap(user => {
                if (user) {
                    this.setCurrentUser(user);
                    this.startTokenRefreshInterval();
                }  
            })
        );
    }

    logout() {
        return this.api.post<{}, {}>(ApiEndpoints.auth.logout, {}).pipe(
            tap(() => {
                this.currentUser.set(null);
                this.stopTokenRefreshInterval();
            })
        );
    }

    refreshToken() {
        return this.api.post<{}, User>(ApiEndpoints.auth.refreshToken, {}).pipe(
            tap(user => {
                if(user) {
                    this.setCurrentUser(user);
                    this.startTokenRefreshInterval();
                }
            })
        );
    }

    register(request: RegisterRequest) {
        return this.api.post<RegisterRequest, User>(ApiEndpoints.auth.register, request).pipe(
            tap(user => {
                if (user) {
                    this.setCurrentUser(user);
                    this.startTokenRefreshInterval();
                }
            })
        );
    }

    setCurrentUser(user: User) {
        user.roles = this.getRolesFromToken(user);
        this.currentUser.set(user);
    }

    startTokenRefreshInterval() {
        if (this.refreshTimer) return;

        this.refreshTimer = setInterval(() => {
            this.api.post<{}, User>(ApiEndpoints.auth.refreshToken, {}).subscribe({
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