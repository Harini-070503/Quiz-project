import { Component, signal, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { QuizService } from '../service/quiz.service';
import { CategoryService } from '../service/category.service';
import { AuthService } from '../service/auth.service';
import { CategoryDto, QuestionCreateDto } from '../models/models';

@Component({
  templateUrl: './quiz-create.component.html',
  styleUrl: './quiz-create.component.css',
  selector: 'app-quiz-create',
  standalone: true,
  imports: [FormsModule, RouterLink],

})
export class QuizCreateComponent implements OnInit {
  private quizSvc = inject(QuizService);
  private catSvc = inject(CategoryService);
  private auth = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  categories = signal<CategoryDto[]>([]);
  saving = signal(false);
  error = signal('');
  success = signal('');
  isEdit = signal(false);
  editQuizId = signal('');

  quizName = '';
  description = '';
  categoryId = '';
  difficulty = 'Easy';
  passMark = 0;
  timeLimit: number | null = null;
  questions = signal<QuestionCreateDto[]>([]);

  ngOnInit() {
    this.catSvc.getAll().subscribe({ next: c => this.categories.set(c), error: () => {} });
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.editQuizId.set(id);
      this.quizSvc.get(id).subscribe({
        next: q => {
          this.quizName = q.quizName;
          this.description = q.description || '';
          this.categoryId = q.category?.categoryId || '';
          this.difficulty = q.difficultyLevel || 'Easy';
          this.passMark = q.passMark;
          this.timeLimit = q.timeLimit || null;
          this.questions.set((q.questions || []).map(qs => ({
            questionText: qs.questionText,
            options: { optionA: qs.options?.optionA || '', optionB: qs.options?.optionB || '', optionC: qs.options?.optionC || '', optionD: qs.options?.optionD || '', correctOption: qs.options?.correctOption || 'A' }
          })));
        }, error: () => {}
      });
    }
  }

  addQuestion() {
    this.questions.update(qs => [...qs, {
      questionText: '',
      options: { optionA: '', optionB: '', optionC: '', optionD: '', correctOption: 'A' }
    }]);
  }

  removeQuestion(i: number) {
    this.questions.update(qs => qs.filter((_, idx) => idx !== i));
  }

  onSubmit() {
    this.error.set(''); this.success.set('');
    if (!this.quizName.trim()) { this.error.set('Quiz name is required.'); return; }
    if (!this.categoryId) { this.error.set('Please select a category.'); return; }

    this.saving.set(true);
    const userId = this.auth.currentUser()?.userId!;
    const dto = {
      userId, quizName: this.quizName, description: this.description,
      categoryId: this.categoryId, passMark: this.passMark,
      totalQuestion: this.questions().length,
      difficultyLevel: this.difficulty,
      timeLimit: this.timeLimit || undefined,
      questions: this.questions()
    };

    const obs = this.isEdit()
      ? this.quizSvc.update(this.editQuizId(), dto)
      : this.quizSvc.create(dto);

    obs.subscribe({
      next: () => { this.saving.set(false); this.success.set('Quiz saved!'); setTimeout(() => this.router.navigate(['/dashboard']), 1200); },
      error: (e) => { this.saving.set(false); this.error.set(e?.error?.message || 'Failed to save quiz.'); }
    });
  }
}
