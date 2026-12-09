import { inject, Injectable } from '@angular/core';
import { map } from 'rxjs';
import { ApiClientService } from '@core/http/api-client-service';
import { AssetService } from '@core/http/asset-service';
import { ApiEndpoints } from '@core/http/endpoints';
import { AgeRating } from '@core/models/age-rating';

@Injectable({
    providedIn: 'root'
})
export class AdminService {
    private api = inject(ApiClientService);
    private assetService = inject(AssetService);

    addAgeRating(request: FormData) {
        return this.api.post<FormData, AgeRating>(ApiEndpoints.admin.addRating, request);
    }

    getAgeRatings() {
        return this.api.get<AgeRating[]>(ApiEndpoints.admin.getRatings).pipe(
            map(ratings =>
                ratings.map(r => ({
                    ...r,
                    imageUrl: this.assetService.getImageUrl(r.imageUrl)
                }))
            )
        );
    }
}
