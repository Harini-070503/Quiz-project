import { Component, signal, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { UserService } from '../service/user.service';
import { AuthService } from '../service/auth.service';
import { UpdateUserDto, UserDto } from '../models/models';

@Component({
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.css',
  selector: 'app-profile',
  standalone: true,
  imports: [FormsModule],

})
export class ProfileComponent implements OnInit {
  auth = inject(AuthService);
  private userSvc = inject(UserService);

  form: UpdateUserDto = {};
  saving = signal(false);
  success = signal('');
  error = signal('');

  ngOnInit() {
    const id = this.auth.currentUser()?.userId;
    if (id) {
      this.userSvc.getById(id).subscribe({
        next: (u) => {
          this.form = {
            name: u.name, phoneNumber: u.phoneNumber,
            addressLine1: u.addressLine1, addressLine2: u.addressLine2,
            state: u.state, city: u.city, pincode: u.pincode
          };
        }, error: () => {}
      });
    }
  }

  onSave() {
    this.success.set(''); this.error.set('');
    const id = this.auth.currentUser()?.userId;
    if (!id) return;
    this.saving.set(true);
    this.userSvc.update(id, this.form).subscribe({
      next: () => { this.saving.set(false); this.success.set('Profile updated successfully!'); },
      error: () => { this.saving.set(false); this.error.set('Failed to update profile.'); }
    });
  }
}
