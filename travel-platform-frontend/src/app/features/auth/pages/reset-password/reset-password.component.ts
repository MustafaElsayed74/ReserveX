import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, AbstractControl } from '@angular/forms';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
    selector: 'app-reset-password',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, RouterLink],
    templateUrl: './reset-password.component.html',
    styleUrl: './reset-password.component.scss'
})
export class ResetPasswordComponent implements OnInit {
    resetForm: FormGroup;
    isLoading = false;
    errorMessage = '';
    email = '';

    constructor(
        private fb: FormBuilder,
        private authService: AuthService,
        private router: Router,
        private route: ActivatedRoute
    ) {
        this.resetForm = this.fb.group({
            otp: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6), Validators.pattern('^[0-9]*$')]],
            new_password: ['', [Validators.required, Validators.minLength(8)]],
            confirm_password: ['', [Validators.required]]
        }, { validators: this.passwordMatchValidator });
    }

    ngOnInit(): void {
        this.route.queryParams.subscribe(params => {
            this.email = params['email'] || '';
            if (!this.email) {
                this.router.navigate(['/auth/forgot-password']);
            }
        });
    }

    passwordMatchValidator(group: AbstractControl) {
        const password = group.get('new_password')?.value;
        const confirm = group.get('confirm_password')?.value;
        return password === confirm ? null : { mismatch: true };
    }

    onSubmit(): void {
        if (this.resetForm.invalid || !this.email) return;

        this.isLoading = true;
        this.errorMessage = '';

        this.authService.resetPassword({
            email: this.email,
            otp: this.resetForm.value.otp,
            new_password: this.resetForm.value.new_password
        }).subscribe({
            next: (response) => {
                this.isLoading = false;
                if (response.success) {
                    this.router.navigate(['/auth/login'], {
                        queryParams: { message: 'Password reset successfully. Please login.' }
                    });
                }
            },
            error: (error) => {
                this.isLoading = false;
                this.errorMessage = error.error?.message || 'Password reset failed.';
            }
        });
    }
}
