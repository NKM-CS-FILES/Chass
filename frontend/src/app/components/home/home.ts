import { Component, inject, signal } from "@angular/core";
import { ApiService } from "../../services/ApiService";
import { Router } from "@angular/router";
import { ChassCardComponent } from "../chass-card/chass-card";
import { NzSelectModule } from "ng-zorro-antd/select";
import { NzIconModule } from "ng-zorro-antd/icon";
import { NzButtonComponent } from "ng-zorro-antd/button";
import { FormsModule } from "@angular/forms";
import { NzTooltipModule } from "ng-zorro-antd/tooltip";
import { GameService } from "../../services/GameService";
import { NzMessageService } from "ng-zorro-antd/message";

@Component({
    selector: "chass-home",
    templateUrl: "./home.html",
    imports: [
        ChassCardComponent,
        NzButtonComponent,
        FormsModule,
        NzSelectModule,
        NzIconModule,
        NzTooltipModule
    ]
})
export class HomeComponent {
    private api     = inject(ApiService);
    private router  = inject(Router);
    private hub     = inject(GameService)
    private message = inject(NzMessageService);

    gameCode = signal<string>("");

    ngOnInit() {
        if (!this.api.isLoggedIn())
            this.router.navigate(["/login"]);
    }

    onCodeInput(el: HTMLInputElement) {
        const digits = el.value.replace(/\D/g, "").slice(0, 8);
        el.value = digits;
        this.gameCode.set(digits);
    }

    logout() {
        this.api.logout();
        this.router.navigate(["/login"]);
    }

    newGame() {
        this.router.navigate(["/setup"]);
    }

    async joinGame() {
        const code = this.gameCode();

        console.log("AAA");

        if (code.length !== 8)
            return;

        console.log("BBB");


        const ok = await this.hub.join(code);

        console.log("CCC");

        if (!ok)
            this.message.error("Invalid game code");
    }
}
