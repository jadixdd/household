<template>
  <div class="login-container">
    <div class="login-box">
      <h1>Вход в систему</h1>
      <form @submit.prevent="submitLogin">
        <div class="input-group">
          <label for="username">Имя пользователя:</label>
          <input v-model="username" type="text" id="username" required />
        </div>
        <div class="input-group">
          <label for="password">Пароль:</label>
          <input v-model="password" type="password" id="password" required />
        </div>
        <button type="submit" class="login-button">Войти</button>
      </form>
      <p v-if="error" class="error">{{ error }}</p>
    </div>
  </div>
</template>

<script>
  import axios from 'axios';

  export default {
    name: 'Login',
    data() {
      return {
        username: '',
        password: '',
        error: ''
      };
    },
    methods: {
      async submitLogin() {
        try {
          const response = await axios.post('http://localhost:7188/api/users/login', {
            username: this.username,
            password: this.password
          });

          if (response.data.success) {
            // Сохраните токен (пример)
            localStorage.setItem('token', response.data.token);
            this.$router.push('/main');
          }
        } catch (err) {
          this.error = err.response?.data?.message || 'Ошибка при входе';
        }
      }
    }
  };
</script>

<style scoped>
  .login-container {
    display: flex;
    justify-content: center;
    align-items: center;
    height: 100vh;
  }

  .login-box {
    background: rgba(255, 255, 255, 0.8);
    padding: 2rem;
    border-radius: 20px; /* Более закругленное окно */
    width: 300px;
    text-align: center;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
  }

  .input-group {
    margin-bottom: 1rem;
    text-align: left;
  }

  .error {
    color: #d32f2f;
    margin-top: 1rem;
  }
</style>
