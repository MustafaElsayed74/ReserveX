import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
    selector: 'app-verify-otp',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, RouterLink],
    templateUrl: './verify-otp.component.html',
    styleUrl: './verify-otp.component.scss'
})
export class VerifyOtpComponent implements OnInit {
    otpForm: FormGroup;
    isLoading = false;
    isResending = false;
    errorMessage = '';
    successMessage = '';
    email = '';
    purpose = 'registration';

    constructor(
        private fb: FormBuilder,
        private authService: AuthService,
        private router: Router,
        private route: ActivatedRoute
    ) {
        this.otpForm = this.fb.group({
            otp: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6), Validators.pattern('^[0-9]*$')]]
        });
    }

    ngOnInit(): void {
        this.route.queryParams.subscribe(params => {
            this.email = params['email'] || '';
            this.purpose = params['purpose'] || 'registration';
            if (!this.email) {
                this.router.navigate(['/auth/login']);
            }
        });
    }

    onSubmit(): void {
        if (this.otpForm.invalid || !this.email) return;

        this.isLoading = true;
        this.errorMessage = '';

        this.authService.verifyOtp({ email: this.email, otp: this.otpForm.value.otp }).subscribe({
            next: (response) => {
                this.isLoading = false;
                if (response.success) {
                    this.router.navigate(['/']);
                }
            },
            error: (error) => {
                this.isLoading = false;
                this.errorMessage = error.error?.message || 'OTP verification failed.';
            }
        });
    }

    resendOtp(): void {
        if (!this.email || this.isResending) return;

        this.isResending = true;
        this.errorMessage = '';
        this.successMessage = '';

        this.authService.resendOtp({ email: this.email }).subscribe({
            next: (response) => {
                this.isResending = false;
                if (response.success) {
                    this.successMessage = 'A new OTP has been sent to your email.';
                }
            },
            error: (error) => {
                this.isResending = false;
                this.errorMessage = error.error?.message || 'Failed to resend OTP.';
            }
        });
    }
}
