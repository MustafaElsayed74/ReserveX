import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse, PagedResponse } from '../models/api-response.models';
import {
    TourListDto,
    TourDetailDto,
    TourFilterRequest,
    CheckAvailabilityRequest,
    AvailabilityResponse
} from '../models/tour.models';

@Injectable({ providedIn: 'root' })
export class TourService {
    private readonly apiUrl = `${environment.apiUrl}/tours`;

    constructor(private http: HttpClient) { }

    getTours(filter: TourFilterRequest): Observable<ApiResponse<PagedResponse<TourListDto>>> {
        let params = new HttpParams();
        if (filter.search) params = params.set('search', filter.search);
        if (filter.location) params = params.set('location', filter.location);
        if (filter.difficulty !== undefined && filter.difficulty !== null) params = params.set('difficulty', filter.difficulty.toString());
        if (filter.minPrice !== undefined) params = params.set('minPrice', filter.minPrice.toString());
        if (filter.maxPrice !== undefined) params = params.set('maxPrice', filter.maxPrice.toString());
        if (filter.minRating !== undefined) params = params.set('minRating', filter.minRating.toString());
        if (filter.dateFrom) params = params.set('dateFrom', filter.dateFrom);
        if (filter.dateTo) params = params.set('dateTo', filter.dateTo);
        if (filter.isRecommended !== undefined) params = params.set('isRecommended', filter.isRecommended.toString());
        if (filter.sortBy) params = params.set('sortBy', filter.sortBy);
        if (filter.sortDescending) params = params.set('sortDescending', 'true');
        if (filter.page) params = params.set('page', filter.page.toString());
        if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());

        return this.http.get<ApiResponse<PagedResponse<TourListDto>>>(this.apiUrl, { params });
    }

    getTourBySlug(slug: string): Observable<ApiResponse<TourDetailDto>> {
        return this.http.get<ApiResponse<TourDetailDto>>(`${this.apiUrl}/${slug}`);
    }

    getRecommended(count: number = 6): Observable<ApiResponse<TourListDto[]>> {
        return this.http.get<ApiResponse<TourListDto[]>>(`${this.apiUrl}/recommended`, {
            params: new HttpParams().set('count', count.toString())
        });
    }

    getSimilar(tourId: number, count: number = 4): Observable<ApiResponse<TourListDto[]>> {
        return this.http.get<ApiResponse<TourListDto[]>>(`${this.apiUrl}/${tourId}/similar`, {
            params: new HttpParams().set('count', count.toString())
        });
    }

    checkAvailability(tourId: number, request: CheckAvailabilityRequest): Observable<ApiResponse<AvailabilityResponse>> {
        return this.http.post<ApiResponse<AvailabilityResponse>>(`${this.apiUrl}/${tourId}/check-availability`, request);
    }
}
