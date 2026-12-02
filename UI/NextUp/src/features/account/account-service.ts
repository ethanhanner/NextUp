import { inject, Injectable } from "@angular/core";
import { ApiClientService } from "../../core/http/api-client-service";

@Injectable({
    providedIn: 'root'
})
export class AccountService {
    private api = inject(ApiClientService);

    
}
