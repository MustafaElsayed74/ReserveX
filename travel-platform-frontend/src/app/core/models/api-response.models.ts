export interface ApiResponse<T> {
    success: boolean;
    data?: T;
    message?: string;
    errors?: ApiError[];
}

export interface ApiError {
    field?: string;
    message: string;
}

export interface PagedResponse<T> {
    items: T[];
    total: number;
    perPage: number;
    currentPage: number;
}
