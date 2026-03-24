import { Component, signal, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AttemptService } from '../service/attempt.service';
import { QuizService } from '../service/quiz.service';
import { AttemptResultDto, QuizDto } from '../models/models';
import { DecimalPipe } from '@angular/common';

@Component({
  templateUrl: './attempt-result.component.html',
  styleUrl: './attempt-result.component.css',
  selector: 'app-attempt-result',
  standalone: true,
  imports: [RouterLink, DecimalPipe],

})
export class AttemptResultComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private attemptSvc = inject(AttemptService);

  result = signal<AttemptResultDto | null>(null);
  loading = signal(true);

  confetti = Array.from({ length: 15 }, () => ({
    x: Math.random() * 100,
    color: ['#a78bfa','#34d399','#fbbf24','#f87171','#60a5fa'][Math.floor(Math.random() * 5)],
    delay: Math.random() * 3
  }));

  correctCount = () => this.result()?.feedback.filter(f => f.isCorrect).length ?? 0;
  wrongCount = () => this.result()?.feedback.filter(f => !f.isCorrect).length ?? 0;

  ringOffset() {
    const pct = this.result()?.percentage ?? 0;
    const circumference = 326.7;
    return circumference - (pct / 100) * circumference;
  }

  ringColor() {
    const pct = this.result()?.percentage ?? 0;
    if (pct >= 80) return '#34d399';
    if (pct >= 50) return '#fbbf24';
    return '#f87171';
  }

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('attemptId')!;
    this.attemptSvc.get(id).subscribe({
      next: r => { this.result.set(r); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }
}
