import { HttpClient, HttpParams } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { environment } from "@env/environment";
import { Observable } from "rxjs";

export type QueryParams = Record<string, string | number | boolean | null | undefined>;

export interface ApiRequestOptions {
    params?: QueryParams;
}

@Injectable({
    providedIn: 'root'
})
export class ApiClientService {
    private readonly http = inject(HttpClient);
    private readonly baseUrl = environment.apiBaseUrl;

    get<T>(endpoint: string, options?: ApiRequestOptions): Observable<T> {
        return this.http.get<T>(this.buildUrl(endpoint), this.buildOptions(options));
    }

    post<TRequest, TResponse>(endpoint: string, body: TRequest, options?: ApiRequestOptions): Observable<TResponse> {
        return this.http.post<TResponse>(this.buildUrl(endpoint), body, this.buildOptions(options));
    }

    put<TRequest, TResponse>(endpoint: string, body: TRequest, options?: ApiRequestOptions): Observable<TResponse> {
        return this.http.put<TResponse>(this.buildUrl(endpoint), body, this.buildOptions(options));
    }

    patch<TRequest, TResponse>(endpoint: string, body: TRequest, options?: ApiRequestOptions): Observable<TResponse> {
        return this.http.patch<TResponse>(this.buildUrl(endpoint), body, this.buildOptions(options));
    }

    delete<T>(endpoint: string, options?: ApiRequestOptions): Observable<T> {
        return this.http.delete<T>(this.buildUrl(endpoint), this.buildOptions(options));
    }

    private buildUrl(endpoint: string): string {
        const normalizedEndpoint = endpoint.startsWith('/')
            ? endpoint.substring(1)
            : endpoint;
        return `${this.baseUrl}/${normalizedEndpoint}`;
    }

    private buildOptions(options?: ApiRequestOptions) {
        let params = new HttpParams();

        if (options?.params) {
            Object.entries(options.params)
                .filter(([, value]) =>
                    value !== null && value !== undefined)
                .forEach(([key, value]) => {
                    params = params.set(key, String(value));
                });
        }

        return { params };
    }
}