import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
    selector: 'app-home',
    standalone: true,
    imports: [CommonModule, RouterLink],
    template: `
    <div class="home-container">
      <nav class="navbar">
        <div class="logo">TravelPlatform</div>
        <div class="nav-actions">
          <ng-container *ngIf="authService.isAuthenticated; else loginBtn">
            <span class="welcome">Welcome, {{ authService.currentUser?.first_name }}</span>
            <button class="btn-outline" (click)="authService.logout()">Logout</button>
          </ng-container>
          <ng-template #loginBtn>
            <a routerLink="/auth/login" class="btn-primary">Sign In</a>
            <a routerLink="/auth/register" class="btn-outline">Sign Up</a>
          </ng-template>
        </div>
      </nav>

      <main class="hero">
        <h1>Explore the World</h1>
        <p>Book tours, flights, cars, and hotels — all in one place.</p>
      </main>
    </div>
  `,
    styles: [`
    .home-container { min-height: 100vh; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; }
    .navbar { display: flex; justify-content: space-between; align-items: center; padding: 1rem 2rem; }
    .logo { font-size: 1.5rem; font-weight: 700; }
    .nav-actions { display: flex; align-items: center; gap: 1rem; }
    .welcome { font-size: 0.9rem; }
    .hero { display: flex; flex-direction: column; align-items: center; justify-content: center; text-align: center; padding: 6rem 2rem; }
    .hero h1 { font-size: 3rem; margin-bottom: 1rem; }
    .hero p { font-size: 1.25rem; opacity: 0.9; }
    .btn-primary { background: white; color: #764ba2; padding: 0.6rem 1.5rem; border-radius: 8px; text-decoration: none; font-weight: 600; border: none; cursor: pointer; }
    .btn-outline { background: transparent; color: white; padding: 0.6rem 1.5rem; border-radius: 8px; text-decoration: none; font-weight: 600; border: 2px solid white; cursor: pointer; }
  `]
})
export class HomeComponent {
    constructor(public authService: AuthService) { }
}
