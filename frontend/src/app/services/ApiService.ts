import { HttpClient } from "@angular/common/http";
import { computed, inject, Injectable, signal } from "@angular/core";
import { Router } from "@angular/router";
import { firstValueFrom, map, tap } from "rxjs";

// I litturally wuv singletons...

const API = "http://localhost:5000/api";
const AUTH_LOCAL_KEY = "authorization";

// todo: combine login / register dto backend too
interface LoginDto {
    username: string;
    password: string;
};

interface LoginResultDto {
    authorization: string;
};

interface RegisterDto {
    username: string;
    password: string;
};

@Injectable({ providedIn: "root" })
export class ApiService {
    private http   = inject(HttpClient);
    private router = inject(Router);

    token = signal<string | null>(localStorage.getItem(AUTH_LOCAL_KEY));
    isLoggedIn = computed(() => this.token() !== null);

    private setAuthToken(token: string | null) {
        if (token) {
            localStorage.setItem(AUTH_LOCAL_KEY, token);
        }
        else {
            localStorage.removeItem(AUTH_LOCAL_KEY);
        }

        this.token.set(token);
    }

    register(username: string, password: string) {
        // god I hate rxjs
        const reqDto : RegisterDto = { username, password };
        const obs = this.http.post<LoginResultDto>(`${API}/auth/register`, reqDto);

        return obs.pipe(tap(r => this.setAuthToken(r.authorization)), map(() => undefined));
    }

    login(username: string, password: string) {
        const reqDto : LoginDto = { username, password };
        const obs = this.http.post<LoginResultDto>(`${API}/auth/login`, reqDto);

        return obs.pipe(tap(r => this.setAuthToken(r.authorization)), map(() => undefined));
    }

    logout() {
        this.setAuthToken(null);
    }
}
