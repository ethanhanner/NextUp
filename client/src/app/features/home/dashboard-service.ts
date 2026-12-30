import { inject, Injectable } from '@angular/core';
import { ApiClientService } from '@core/http/api-client-service';
import { Dashboard } from './models/dashboard';
import { ApiEndpoints } from '@core/http/endpoints';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
    private api = inject(ApiClientService);

    getDashboard() {
        return this.api.get<Dashboard>(ApiEndpoints.dashboard.get);
    }
}
