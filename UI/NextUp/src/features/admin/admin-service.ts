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
        return this.api.post<FormData, AgeRating>(ApiEndpoints.admin.ratings.add, request).pipe(
            map(rating => this.mapRating(rating))
        );
    }

    editAgeRating(id: number, data: FormData) {
        return this.api.put<FormData, AgeRating>(ApiEndpoints.admin.ratings.edit(id), data).pipe(
            map(rating => this.mapRating(rating))
        );
    }

    getAgeRatings() {
        return this.api.get<AgeRating[]>(ApiEndpoints.admin.ratings.getAll).pipe(
            map(ratings => ratings.map(r => this.mapRating(r)))
        );
    }

    private mapRating(rating: AgeRating): AgeRating {
        return {
            ...rating,
            imageUrl: this.assetService.getImageUrl(rating.imageUrl)
        };
    }
}
