import { inject, Injectable } from '@angular/core';
import { ApiClientService } from '@core/http/api-client-service';
import { ApiEndpoints } from '@core/http/endpoints';
import { AgeRating } from '@core/models/age-rating';

@Injectable({
    providedIn: 'root'
})
export class AdminService {
    private api = inject(ApiClientService);

    addAgeRating(request: FormData) {
        return this.api.post<FormData, AgeRating>(ApiEndpoints.admin.addRating, request);
    }
}
