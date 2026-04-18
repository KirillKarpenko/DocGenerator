import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { NavbarComponent } from '../navbar/navbar.component';
import { AuthService } from '../../services/auth.service';
import { UserService } from '../../services/user.service';
import { UserDto } from '../../models/models';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss'],
})
export class ProfileComponent implements OnInit {
  user: UserDto | null = null;
  loading = true;

  constructor(
    private userService: UserService,
    private auth: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.userService.getProfile().subscribe({
      next: (u) => { this.user = u; this.loading = false; },
      error: () => {
        this.user = this.auth.currentUser$.value;
        this.loading = false;
      },
    });
  }

  get initials(): string {
    return this.user?.username?.slice(0, 2)?.toUpperCase() || 'ME';
  }

  get roleLabel(): string {
    return this.user?.role === 1 ? 'Admin' : 'User';
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
