import { Injectable } from "@angular/core";
import { environment } from "@env/environment";

@Injectable({
    providedIn: 'root'
})
export class AssetService {
    private readonly imageBaseUrl = environment.imageUrl;

    getImageUrl(filename: string | null | undefined): string {
        if (!filename) {
            return '/images/placeholder.png';
        }

        return `${this.imageBaseUrl}/${filename}`;
    }
}