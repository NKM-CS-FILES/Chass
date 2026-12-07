import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { ApiService } from '../../services/ApiService';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ChassCardComponent } from '../chass-card/chass-card';

@Component({
    selector: "chass-login",
    templateUrl: "./login.html",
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
export class LoginComponent {
    private api     = inject(ApiService);
    private router  = inject(Router);
    private message = inject(NzMessageService);

    username = signal<string | null>(null);
    password = signal<string | null>(null);

    isLoggingIn = signal<boolean>(false);

    areFieldsValid = computed(() => {
        const username = this.username();
        const password = this.password();

        if (!username || !password)
            return false;

        return username.trim().length !== 0
            && password.trim().length !== 0;
    })

    ngOnInit() {
        if (this.api.isLoggedIn())
            this.router.navigate(["/"]);
    }

    login() {
        if (!this.areFieldsValid() || this.isLoggingIn())
            return;

        this.api.login(this.username()!, this.password()!).subscribe({
            complete: () => {
                this.message.success("Logged in");
                this.router.navigate(["/"]);
            },
            error: err => this.message.error("Invalid login details")
        })
    }
};
