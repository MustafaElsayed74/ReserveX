import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap, catchError, throwError, BehaviorSubject } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
    AuthResponse,
    LoginRequest,
    RegisterRequest,
    VerifyOtpRequest,
    ResendOtpRequest,
    ForgotPasswordRequest,
    ResetPasswordRequest,
    RefreshTokenRequest,
    UserDto,
    UpdateProfileRequest,
    ChangePasswordRequest
} from '../models/auth.models';
import { ApiResponse } from '../models/api-response.models';

@Injectable({ providedIn: 'root' })
export class AuthService {
    private readonly apiUrl = `${environment.apiUrl}`;
    private readonly TOKEN_KEY = 'access_token';
    private readonly REFRESH_KEY = 'refresh_token';
    private readonly USER_KEY = 'user';

    private currentUserSubject = new BehaviorSubject<UserDto | null>(this.getStoredUser());
    public currentUser$ = this.currentUserSubject.asObservable();

    constructor(private http: HttpClient, private router: Router) { }

    get isAuthenticated(): boolean {
        return !!this.getToken();
    }

    get currentUser(): UserDto | null {
        return this.currentUserSubject.value;
    }

    getToken(): string | null {
        return localStorage.getItem(this.TOKEN_KEY);
    }

    getRefreshToken(): string | null {
        return localStorage.getItem(this.REFRESH_KEY);
    }

    register(request: RegisterRequest): Observable<ApiResponse<{ message: string }>> {
        return this.http.post<ApiResponse<{ message: string }>>(`${this.apiUrl}/auth/register`, request);
    }

    login(request: LoginRequest): Observable<ApiResponse<AuthResponse>> {
        return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/auth/login`, request).pipe(
            tap(response => {
                if (response.success && response.data) {
                    this.storeAuthData(response.data);
                }
            })
        );
    }

    verifyOtp(request: VerifyOtpRequest): Observable<ApiResponse<AuthResponse>> {
        return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/auth/verify-otp`, request).pipe(
            tap(response => {
                if (response.success && response.data) {
                    this.storeAuthData(response.data);
                }
            })
        );
    }

    resendOtp(request: ResendOtpRequest): Observable<ApiResponse<{ message: string }>> {
        return this.http.post<ApiResponse<{ message: string }>>(`${this.apiUrl}/auth/resend-otp`, request);
    }

    forgotPassword(request: ForgotPasswordRequest): Observable<ApiResponse<{ message: string }>> {
        return this.http.post<ApiResponse<{ message: string }>>(`${this.apiUrl}/auth/forgot-password`, request);
    }

    resetPassword(request: ResetPasswordRequest): Observable<ApiResponse<{ message: string }>> {
        return this.http.post<ApiResponse<{ message: string }>>(`${this.apiUrl}/auth/reset-password`, request);
    }

    refreshToken(): Observable<ApiResponse<AuthResponse>> {
        const refresh_token = this.getRefreshToken();
        return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/auth/refresh-token`, { refresh_token }).pipe(
            tap(response => {
                if (response.success && response.data) {
                    this.storeAuthData(response.data);
                }
            }),
            catchError(error => {
                this.logout();
                return throwError(() => error);
            })
        );
    }

    getProfile(): Observable<ApiResponse<UserDto>> {
        return this.http.get<ApiResponse<UserDto>>(`${this.apiUrl}/users/me`);
    }

    updateProfile(request: UpdateProfileRequest): Observable<ApiResponse<UserDto>> {
        return this.http.put<ApiResponse<UserDto>>(`${this.apiUrl}/users/me`, request).pipe(
            tap(response => {
                if (response.success && response.data) {
                    localStorage.setItem(this.USER_KEY, JSON.stringify(response.data));
                    this.currentUserSubject.next(response.data);
                }
            })
        );
    }

    changePassword(request: ChangePasswordRequest): Observable<ApiResponse<{ message: string }>> {
        return this.http.post<ApiResponse<{ message: string }>>(`${this.apiUrl}/users/me/change-password`, request);
    }

    logout(): void {
        localStorage.removeItem(this.TOKEN_KEY);
        localStorage.removeItem(this.REFRESH_KEY);
        localStorage.removeItem(this.USER_KEY);
        this.currentUserSubject.next(null);
        this.router.navigate(['/auth/login']);
    }

    private storeAuthData(auth: AuthResponse): void {
        localStorage.setItem(this.TOKEN_KEY, auth.access_token);
        localStorage.setItem(this.REFRESH_KEY, auth.refresh_token);
        localStorage.setItem(this.USER_KEY, JSON.stringify(auth.user));
        this.currentUserSubject.next(auth.user);
    }

    private getStoredUser(): UserDto | null {
        const user = localStorage.getItem(this.USER_KEY);
        return user ? JSON.parse(user) : null;
    }
}
