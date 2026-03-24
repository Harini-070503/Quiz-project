import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../service/auth.service';

@Component({
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css',
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],

})
export class NavbarComponent {
  auth = inject(AuthService);
}
