import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { TourService } from '../../../../core/services/tour.service';
import {
    TourDetailDto,
    TourListDto,
    TourScheduleDto,
    TourPriceTierDto,
    TourDifficulty,
    DIFFICULTY_LABELS,
    CheckAvailabilityRequest,
    AvailabilityResponse
} from '../../../../core/models/tour.models';

@Component({
    selector: 'app-tour-detail',
    standalone: true,
    imports: [CommonModule, RouterLink, FormsModule],
    templateUrl: './tour-detail.component.html',
    styleUrls: ['./tour-detail.component.scss']
})
export class TourDetailComponent implements OnInit {
    tour: TourDetailDto | null = null;
    similarTours: TourListDto[] = [];
    loading = true;
    activeTab: 'overview' | 'itinerary' | 'inclusions' | 'reviews' = 'overview';
    selectedImageIndex = 0;

    // Booking form
    selectedSchedule: TourScheduleDto | null = null;
    adults = 1;
    children = 0;
    infants = 0;
    availability: AvailabilityResponse | null = null;
    checkingAvailability = false;

    difficultyLabels = DIFFICULTY_LABELS;

    constructor(
        private tourService: TourService,
        private route: ActivatedRoute
    ) {}

    ngOnInit(): void {
        this.route.params.subscribe(params => {
            this.loadTour(params['slug']);
        });
    }

    loadTour(slug: string): void {
        this.loading = true;
        this.tourService.getTourBySlug(slug).subscribe({
            next: (res) => {
                if (res.success && res.data) {
                    this.tour = res.data;
                    this.loadSimilarTours(res.data.id);
                    if (res.data.schedules?.length > 0) {
                        this.selectedSchedule = res.data.schedules[0];
                    }
                }
                this.loading = false;
            },
            error: () => {
                this.loading = false;
            }
        });
    }

    loadSimilarTours(tourId: number): void {
        this.tourService.getSimilar(tourId).subscribe({
            next: (res) => {
                if (res.success && res.data) {
                    this.similarTours = res.data;
                }
            }
        });
    }

    selectImage(index: number): void {
        this.selectedImageIndex = index;
    }

    get currentImage(): string {
        if (this.tour?.images?.length && this.selectedImageIndex < this.tour.images.length) {
            return this.tour.images[this.selectedImageIndex].url;
        }
        return this.tour?.mainImageUrl || 'assets/placeholder-tour.jpg';
    }

    get allImages(): { url: string; caption: string | null }[] {
        const imgs: { url: string; caption: string | null }[] = [];
        if (this.tour?.mainImageUrl) {
            imgs.push({ url: this.tour.mainImageUrl, caption: 'Main' });
        }
        if (this.tour?.images) {
            for (const img of this.tour.images) {
                imgs.push({ url: img.url, caption: img.caption });
            }
        }
        return imgs;
    }

    getDifficultyLabel(d: TourDifficulty): string {
        return DIFFICULTY_LABELS[d] || 'Unknown';
    }

    getDifficultyClass(d: TourDifficulty): string {
        return 'diff-' + d;
    }

    getPriceTierForSchedule(schedule: TourScheduleDto): TourPriceTierDto | undefined {
        return this.tour?.priceTiers.find(p => p.id === schedule.priceTierId);
    }

    getLowestPrice(): number | null {
        if (!this.tour?.priceTiers?.length) return null;
        return Math.min(...this.tour.priceTiers.map(p => p.adultPrice));
    }

    onScheduleSelect(schedule: TourScheduleDto): void {
        this.selectedSchedule = schedule;
        this.availability = null;
    }

    checkAvailability(): void {
        if (!this.tour || !this.selectedSchedule) return;
        this.checkingAvailability = true;

        const request: CheckAvailabilityRequest = {
            scheduleId: this.selectedSchedule.id,
            adults: this.adults,
            children: this.children,
            infants: this.infants
        };

        this.tourService.checkAvailability(this.tour.id, request).subscribe({
            next: (res) => {
                if (res.success && res.data) {
                    this.availability = res.data;
                }
                this.checkingAvailability = false;
            },
            error: () => {
                this.checkingAvailability = false;
            }
        });
    }

    getUpcomingSchedules(): TourScheduleDto[] {
        if (!this.tour?.schedules) return [];
        const now = new Date().toISOString();
        return this.tour.schedules
            .filter(s => s.startDate >= now && s.availableSlots > 0)
            .sort((a, b) => a.startDate.localeCompare(b.startDate));
    }
}
