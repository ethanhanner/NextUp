import { inject, Injectable } from '@angular/core';
import { ApiClientService } from '@core/http/api-client-service';
import { GameSearchResult } from './models/game-search-result';
import { ApiEndpoints } from '@core/http/endpoints';

@Injectable({
    providedIn: 'root'
})
export class GamesService {
    private api = inject(ApiClientService);

    searchGames(query: string) {
        return this.api.get<GameSearchResult[]>(ApiEndpoints.games.search, { params: { term: query } });
    }
}
