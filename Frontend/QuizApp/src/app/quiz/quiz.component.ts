import { Component, signal, computed, effect, OnInit, OnDestroy, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { QuizService } from '../service/quiz.service';
import { AttemptService } from '../service/attempt.service';
import { AuthService } from '../service/auth.service';
import { QuizDto, QuestionDto, AttemptAnswerItemDto } from '../models/models';

@Component({
  templateUrl: './quiz.component.html',
  styleUrl: './quiz.component.css',
  selector: 'app-quiz',
  standalone: true,
  imports: [],

})
export class QuizComponent implements OnInit, OnDestroy {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private quizSvc = inject(QuizService);
  private attemptSvc = inject(AttemptService);
  auth = inject(AuthService);

  quiz = signal<QuizDto | null>(null);
  questions = signal<QuestionDto[]>([]);
  currentIndex = signal(0);
  answers = signal<(string | null)[]>([]);
  timeLeft = signal(30);
  loading = signal(true);
  error = signal('');
  submitting = signal(false);
  animateIn = signal(true);

  private timerInterval: any;
  private startedAt = new Date().toISOString();

  selectedAnswer = computed(() => this.answers()[this.currentIndex()]);
  currentQuestion = computed(() => this.questions()[this.currentIndex()] ?? null);
  progressPct = computed(() => ((this.currentIndex() + 1) / (this.questions().length || 1)) * 100);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.quizSvc.get(id).subscribe({
      next: (q) => {
        this.quiz.set(q);
        const qs = q.questions ?? [];
        this.questions.set(qs);
        this.answers.set(new Array(qs.length).fill(null));
        this.loading.set(false);
        this.startTimer(q.timeLimit ? Math.floor((q.timeLimit * 60) / qs.length) : 30);
      },
      error: () => { this.loading.set(false); this.error.set('Quiz not found or failed to load.'); }
    });
  }

  startTimer(seconds: number) {
    this.timeLeft.set(seconds);
    clearInterval(this.timerInterval);
    this.timerInterval = setInterval(() => {
      const t = this.timeLeft() - 1;
      if (t <= 0) { this.timeLeft.set(0); this.autoNext(); }
      else this.timeLeft.set(t);
    }, 1000);
  }

  autoNext() {
    if (this.currentIndex() < this.questions().length - 1) this.nextQuestion();
    else this.submitQuiz();
  }

  selectAnswer(opt: string) {
    const copy = [...this.answers()];
    copy[this.currentIndex()] = opt;
    this.answers.set(copy);
  }

  nextQuestion() {
    if (this.currentIndex() < this.questions().length - 1) {
      this.animateIn.set(false);
      setTimeout(() => { this.currentIndex.update(i => i + 1); this.animateIn.set(true); }, 50);
      this.startTimer(this.quiz()?.timeLimit ? Math.floor((this.quiz()!.timeLimit! * 60) / this.questions().length) : 30);
    }
  }

  prevQuestion() {
    if (this.currentIndex() > 0) {
      this.animateIn.set(false);
      setTimeout(() => { this.currentIndex.update(i => i - 1); this.animateIn.set(true); }, 50);
    }
  }

  jumpTo(i: number) {
    this.animateIn.set(false);
    setTimeout(() => { this.currentIndex.set(i); this.animateIn.set(true); }, 50);
  }

  submitQuiz() {
    clearInterval(this.timerInterval);
    this.submitting.set(true);
    
    const userId = this.auth.currentUser()?.userId;
    const quizId = this.quiz()?.quizId;
    
    // Validation
    if (!userId) {
      console.error('User ID is missing');
      this.error.set('User not logged in. Please login again.');
      this.submitting.set(false);
      return;
    }
    
    if (!quizId) {
      console.error('Quiz ID is missing');
      this.error.set('Quiz data is invalid. Please try again.');
      this.submitting.set(false);
      return;
    }
    
    const answers: AttemptAnswerItemDto[] = this.questions()
      .map((q, i) => ({ 
        questionId: q.questionId, 
        chosenOption: this.answers()[i] || 'A' 
      }));
    
    const payload = {
      quizId, 
      userId, 
      answers,
      startedAtUtc: this.startedAt,
      endedAtUtc: new Date().toISOString()
    };
    
    console.log('Submitting quiz attempt:', payload);
    
    this.attemptSvc.submit(payload).subscribe({
      next: (res) => { 
        console.log('Quiz submitted successfully:', res);
        this.submitting.set(false); 
        this.router.navigate(['/result', res.attemptAnswerId]); 
      },
      error: (err) => { 
        console.error('Quiz submission failed:', err);
        this.submitting.set(false); 
        
        // Better error messages
        let errorMsg = 'Failed to submit quiz. Please try again.';
        if (err.status === 0) {
          errorMsg = 'Cannot connect to server. Please check if the backend is running.';
        } else if (err.status === 401) {
          errorMsg = 'Session expired. Please login again.';
        } else if (err.status === 400) {
          errorMsg = err.error?.message || 'Invalid quiz data. Please try again.';
        } else if (err.status === 500) {
          errorMsg = 'Server error occurred. Please try again later.';
        }
        
        this.error.set(errorMsg); 
      }
    });
  }

  goBack() { clearInterval(this.timerInterval); this.router.navigate(['/dashboard']); }
  ngOnDestroy() { clearInterval(this.timerInterval); }
}
