import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { HomeComponent } from './components/home/home';
import { GameSetupComponent } from './components/game-setup/game-setup';
import { GameComponent } from './components/game/game';

export const routes: Routes = [
    { path: "",          component: HomeComponent      },
    { path: "login",     component: LoginComponent     },
    { path: "register",  component: RegisterComponent  },
    { path: "setup",     component: GameSetupComponent },
    { path: "game/:id",  component: GameComponent      },
];
