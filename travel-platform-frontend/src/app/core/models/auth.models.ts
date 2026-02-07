export interface RegisterRequest {
    first_name: string;
    last_name: string;
    email: string;
    password: string;
    phone?: string;
}

export interface LoginRequest {
    email: string;
    password: string;
}

export interface VerifyOtpRequest {
    email: string;
    otp: string;
}

export interface ResendOtpRequest {
    email: string;
}

export interface ForgotPasswordRequest {
    email: string;
}

export interface ResetPasswordRequest {
    email: string;
    otp: string;
    new_password: string;
}

export interface RefreshTokenRequest {
    refresh_token: string;
}

export interface ChangePasswordRequest {
    current_password: string;
    new_password: string;
}

export interface UpdateProfileRequest {
    first_name: string;
    last_name: string;
    phone?: string;
}

export interface AuthResponse {
    access_token: string;
    refresh_token: string;
    expires_at: string;
    user: UserDto;
}

export interface UserDto {
    id: number;
    first_name: string;
    last_name: string;
    email: string;
    phone?: string;
    avatar_url?: string;
    role: string;
    status: string;
}
