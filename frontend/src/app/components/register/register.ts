import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ApiService } from '../../services/ApiService';
import { ChassCardComponent } from '../chass-card/chass-card';


@Component({
    selector: "chass-register",
    templateUrl: "./register.html",
    imports: [
    RouterModule,
    FormsModule,
    NzInputModule,
    NzIconModule,
    NzButtonModule,
    NzDividerModule,
    ChassCardComponent
]
})
export class RegisterComponent {
    private api     = inject(ApiService);
    private message = inject(NzMessageService);
    private router  = inject(Router);

    username  = signal<string | null>(null);
    password1 = signal<string | null>(null);
    password2 = signal<string | null>(null);

    usernameError = computed(() => {
        const u = this.username();

        if (u === null)
            return null;

        if (u.trim().length < 3)
            return "At least 3 characters";

        if (!/^\w+$/.test(u))
            return "Letters, numbers and _ only";

        return null;
    });

    password1Error = computed(() => {
        const p = this.password1();

        if (p === null)
            return null;

        if (p.length < 8)
            return "At least 8 characters";

        return null;
    });

    password2Error = computed(() => {
        const p = this.password2();

        if (p === null)
            return null;

        if (p !== this.password1())
            return "Passwords don't match";

        return null;
    });

    canRegister = computed(() =>
        !!this.username()
        && !!this.password2()
        && !this.usernameError()
        && !this.password2Error()
        && this.passwordStrength() >= 2);

    // claude lk pointed me to this, just
    // like those "how long to crack" websites
    passwordEntropy = computed(() => {
        const p = this.password1() ?? "";

        if (!p)
            return 0;

        let pool = 0;

        if (/[a-z]/.test(p))
            pool += 26;

        if (/[A-Z]/.test(p))
            pool += 26;

        if (/\d/.test(p))
            pool += 10;

        // v-- claude recommended
        if (/[^\w]/.test(p))
            pool += 33;

        return p.length * Math.log2(pool);
    });

    passwordStrength = computed(() => {
        const bits = this.passwordEntropy();

        if (bits === 0)
            return 0;

        if (bits < 36)
            return 1;

        if (bits < 50)
            return 2;

        if (bits < 70)
            return 3;

        return 4;
    });

    passwordStrengthLabel = computed(() => ["", "Weak", "Fair", "Good", "Strong"][this.passwordStrength()]);

    passwordStrengthColor = computed(() => ["", "bg-red-400", "bg-orange-400", "bg-yellow-400", "bg-emerald-400"][this.passwordStrength()]);

    ngOnInit() {
        if (this.api.isLoggedIn())
            this.router.navigate(["/"]);
    }

    register() {
        if (!this.canRegister())
            return;

        this.api.register(this.username()!, this.password1()!).subscribe({
            complete: () => {
                this.message.success("Registered");
                this.router.navigate(["/"]);
            },
            error: err => this.message.error("Failed To Register")
        });
    }
};
