import { Component, inject } from "@angular/core";
import { ApiService } from "../../services/ApiService";
import { Router } from "@angular/router";
import { ChassCardComponent } from "../chass-card/chass-card";
import { NzSelectModule } from "ng-zorro-antd/select";
import { NzIconModule } from "ng-zorro-antd/icon";
import { NzButtonComponent } from "ng-zorro-antd/button";
import { FormsModule } from "@angular/forms";
import { NzTooltipModule } from "ng-zorro-antd/tooltip";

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
    api    = inject(ApiService);
    router = inject(Router);

    ngOnInit() {
        if (!this.api.isLoggedIn())
            this.router.navigate(["/login"]);
    }

    logout() {
        this.api.logout();
        this.router.navigate(["/login"]);
    }

    newGame() {
        this.router.navigate(["/setup"]);
    }
}
