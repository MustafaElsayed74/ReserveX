export interface TourListDto {
    id: number;
    title: string;
    slug: string;
    summary: string;
    mainImageUrl: string | null;
    duration: string;
    location: string;
    difficulty: TourDifficulty;
    isRecommended: boolean;
    averageRating: number | null;
    reviewCount: number;
    startingPrice: number | null;
}

export interface TourDetailDto {
    id: number;
    title: string;
    slug: string;
    summary: string;
    fullDescription: string;
    mainImageUrl: string | null;
    duration: string;
    location: string;
    latitude: number | null;
    longitude: number | null;
    difficulty: TourDifficulty;
    languages: string | null;
    highlights: string[];
    activities: string[];
    inclusions: string[];
    exclusions: string[];
    cancellationPolicy: string | null;
    meetingPoint: string | null;
    transportIncluded: boolean;
    tags: string[];
    isRecommended: boolean;
    providerInfo: string | null;
    averageRating: number | null;
    reviewCount: number;
    createdAt: string;
    schedules: TourScheduleDto[];
    images: TourImageDto[];
    priceTiers: TourPriceTierDto[];
}

export interface TourScheduleDto {
    id: number;
    startDate: string;
    endDate: string | null;
    capacity: number;
    availableSlots: number;
    priceTierId: number;
    priceTierName: string;
}

export interface TourPriceTierDto {
    id: number;
    name: string;
    adultPrice: number;
    childPrice: number;
    infantPrice: number;
    currency: string;
}

export interface TourImageDto {
    id: number;
    url: string;
    caption: string | null;
    sortOrder: number;
}

export interface TourFilterRequest {
    search?: string;
    location?: string;
    difficulty?: TourDifficulty;
    minPrice?: number;
    maxPrice?: number;
    minRating?: number;
    dateFrom?: string;
    dateTo?: string;
    isRecommended?: boolean;
    sortBy?: string;
    sortDescending?: boolean;
    page?: number;
    pageSize?: number;
}

export interface CheckAvailabilityRequest {
    scheduleId: number;
    adults: number;
    children: number;
    infants: number;
}

export interface AvailabilityResponse {
    available: boolean;
    availableSlots: number;
    priceTier: TourPriceTierDto;
    totalPrice: number;
    currency: string;
}

export enum TourDifficulty {
    Easy = 0,
    Moderate = 1,
    Hard = 2,
    Expert = 3
}

export const DIFFICULTY_LABELS: Record<TourDifficulty, string> = {
    [TourDifficulty.Easy]: 'Easy',
    [TourDifficulty.Moderate]: 'Moderate',
    [TourDifficulty.Hard]: 'Hard',
    [TourDifficulty.Expert]: 'Expert'
};
