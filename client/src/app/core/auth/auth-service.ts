import { computed, inject, Injectable, signal } from "@angular/core";
import { ApiClientService } from "@core/http/api-client-service";
import { User } from "@core/models/user";

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private api = inject(ApiClientService);
    currentUser = signal<User | null>(null);

    readonly isLoggedIn = computed(() => !!this.currentUser());
    readonly isAdmin = computed(() => this.currentUser()?.roles.includes('Admin') ?? false);
    readonly isModerator = computed(() => this.currentUser()?.roles.includes('Moderator') ?? false);
}