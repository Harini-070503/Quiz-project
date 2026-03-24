import { Component, signal, computed, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';
import { QuizService } from '../service/quiz.service';
import { CategoryService } from '../service/category.service';
import { LeaderboardService } from '../service/leaderboard.service';
import { AuthService } from '../service/auth.service';
import { QuizDto, CategoryDto, LeaderboardDto } from '../models/models';

@Component({
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink, DecimalPipe],

})
export class DashboardComponent implements OnInit {
  auth = inject(AuthService);
  private quizSvc = inject(QuizService);
  private catSvc = inject(CategoryService);
  private lbSvc = inject(LeaderboardService);

  quizzes = signal<QuizDto[]>([]);
  categories = signal<CategoryDto[]>([]);
  leaderboard = signal<LeaderboardDto[]>([]);
  loading = signal(true);
  selectedCat = signal('');

  filteredQuizzes = computed(() => {
    const cat = this.selectedCat();
    return cat ? this.quizzes().filter(q => q.category?.categoryId === cat) : this.quizzes();
  });

  ngOnInit() {
    this.catSvc.getAll().subscribe({ next: c => this.categories.set(c), error: () => {} });
    this.lbSvc.getTop(undefined, 10).subscribe({ next: l => this.leaderboard.set(l), error: () => {} });
    this.quizSvc.getAll().subscribe({
      next: q => { this.quizzes.set(q); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }
}
