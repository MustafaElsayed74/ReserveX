import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { TourService } from '../../../../core/services/tour.service';
import { TourListDto, TourFilterRequest, TourDifficulty, DIFFICULTY_LABELS } from '../../../../core/models/tour.models';

@Component({
    selector: 'app-tour-list',
    standalone: true,
    imports: [CommonModule, RouterLink, FormsModule],
    templateUrl: './tour-list.component.html',
    styleUrls: ['./tour-list.component.scss']
})
export class TourListComponent implements OnInit {
    tours: TourListDto[] = [];
    totalCount = 0;
    currentPage = 1;
    pageSize = 12;
    totalPages = 0;
    loading = false;
    showFilters = false;

    // Filter model
    filter: TourFilterRequest = {
        page: 1,
        pageSize: 12
    };

    // Filter options
    difficulties = [
        { value: undefined, label: 'All Difficulties' },
        { value: TourDifficulty.Easy, label: 'Easy' },
        { value: TourDifficulty.Moderate, label: 'Moderate' },
        { value: TourDifficulty.Hard, label: 'Hard' },
        { value: TourDifficulty.Expert, label: 'Expert' }
    ];

    sortOptions = [
        { value: '', label: 'Newest First' },
        { value: 'price', label: 'Price' },
        { value: 'rating', label: 'Rating' },
        { value: 'title', label: 'Name' }
    ];

    difficultyLabels = DIFFICULTY_LABELS;
    selectedSort = '';
    searchQuery = '';

    constructor(
        private tourService: TourService,
        private route: ActivatedRoute,
        private router: Router
    ) { }

    ngOnInit(): void {
        this.route.queryParams.subscribe(params => {
            if (params['search']) this.searchQuery = params['search'];
            if (params['location']) this.filter.location = params['location'];
            if (params['page']) this.currentPage = +params['page'];
            this.filter.page = this.currentPage;
            this.filter.search = this.searchQuery;
            this.loadTours();
        });
    }

    loadTours(): void {
        this.loading = true;
        this.filter.page = this.currentPage;
        this.filter.sortBy = this.selectedSort || undefined;

        this.tourService.getTours(this.filter).subscribe({
            next: (res) => {
                if (res.success && res.data) {
                    this.tours = res.data.items;
                    this.totalCount = res.data.total;
                    this.currentPage = res.data.currentPage;
                    this.totalPages = Math.ceil(res.data.total / res.data.perPage);
                }
                this.loading = false;
            },
            error: () => {
                this.loading = false;
            }
        });
    }

    onSearch(): void {
        this.currentPage = 1;
        this.filter.search = this.searchQuery;
        this.updateUrl();
        this.loadTours();
    }

    onFilterChange(): void {
        this.currentPage = 1;
        this.loadTours();
    }

    onSortChange(): void {
        this.currentPage = 1;
        this.loadTours();
    }

    clearFilters(): void {
        this.filter = { page: 1, pageSize: 12 };
        this.searchQuery = '';
        this.selectedSort = '';
        this.currentPage = 1;
        this.loadTours();
    }

    goToPage(page: number): void {
        if (page < 1 || page > this.totalPages) return;
        this.currentPage = page;
        this.updateUrl();
        this.loadTours();
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }

    getPages(): number[] {
        const pages: number[] = [];
        const start = Math.max(1, this.currentPage - 2);
        const end = Math.min(this.totalPages, this.currentPage + 2);
        for (let i = start; i <= end; i++) {
            pages.push(i);
        }
        return pages;
    }

    getDifficultyLabel(d: TourDifficulty): string {
        return DIFFICULTY_LABELS[d] || 'Unknown';
    }

    toggleFilters(): void {
        this.showFilters = !this.showFilters;
    }

    private updateUrl(): void {
        const queryParams: any = {};
        if (this.searchQuery) queryParams.search = this.searchQuery;
        if (this.currentPage > 1) queryParams.page = this.currentPage;
        this.router.navigate([], { queryParams, queryParamsHandling: 'merge' });
    }
}
