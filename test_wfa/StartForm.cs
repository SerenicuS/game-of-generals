namespace test_wfa;

public partial class StartForm : Form
{
    private Button _player_choose;
    private Button _enemy_choose;
    private int[,] game_board_array;
    Button[] _button_array_player = generate_buttons_player();
    Button[] _button_enemy_player = generate_buttons_enemy();
    private Boolean[] _enemy_allow = { false, false, false, false };
    private Label[] allow_position_to_move =
    {
        new Label(),
        new Label(),
        new Label(),
        new Label()
    };
        
    public StartForm()
    {
        InitializeComponent();
        spawn_pieces();
        set_allow_labels();
    }

    public void set_allow_labels()
    {
        Label top = new Label();
       
        Label bottom = new Label();
    
        Label left = new Label();
     
        Label right = new Label();
      
        
        top.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        top.BackColor = Color.Green;
        top.Size = new Size(76, 49);
        top.Tag = 14;
        top.Click += attempt_to_move;
     
        bottom.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        bottom.BackColor = Color.Green;
        bottom.Size = new Size(76, 49);
        bottom.Tag = 15;
        bottom.Click += attempt_to_move;
       
        left.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        left.BackColor = Color.Green;
        left.Size = new Size(76, 49);
        left.Tag = 16;
        left.Click += attempt_to_move;
     
        right.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        right.BackColor = Color.Green;
        right.Size = new Size(76,49);
        right.Tag = 17;
        right.Click += attempt_to_move;
      

        
        allow_position_to_move[0] = top;
        allow_position_to_move[1] = bottom;
        allow_position_to_move[2] = left;
        allow_position_to_move[3] = right;
    }

    void OnClickListener(Button[] button_player_piece)
    {
        for (int i = 0; i < button_player_piece.Length; i++)
        {
            button_player_piece[i].Click += piece_click;
        }

        game_board_visual.Click += cancel_move;

    }

    void cancel_move(object sender, EventArgs e)
    {
        clear_allowed_labels();
    }

    void attempt_to_move(object sender, EventArgs e)
    {
        Label chosenTile = (Label)sender;
        int col = game_board_visual.GetColumn(chosenTile);
        int row = game_board_visual.GetRow(chosenTile);
        
        if (int.Parse(chosenTile.Tag.ToString()) == 14) // top
        {
            game_board_visual.Controls.Remove(_player_choose);
            game_board_visual.Controls.Add(_player_choose, col, row);
            game_board_array[row, col] = int.Parse(_player_choose.Tag.ToString());
            game_board_array[row + 1, col] = -1;
        }
        else if (int.Parse(chosenTile.Tag.ToString()) == 15) // bottom
        {
            game_board_visual.Controls.Remove(_player_choose);
            game_board_visual.Controls.Add(_player_choose, col, row);
            game_board_array[row, col] = int.Parse(_player_choose.Tag.ToString());
            game_board_array[row - 1, col] = -1;
        }
        else if (int.Parse(chosenTile.Tag.ToString()) == 16) // left
        {
            game_board_visual.Controls.Remove(_player_choose);
            game_board_visual.Controls.Add(_player_choose, col, row);
            game_board_array[row, col] = int.Parse(_player_choose.Tag.ToString());
            game_board_array[row, col + 1] = -1;
        }
        else if (int.Parse(chosenTile.Tag.ToString()) == 17) // right
        {
            game_board_visual.Controls.Remove(_player_choose);
            game_board_visual.Controls.Add(_player_choose, col, row);
            game_board_array[row, col] = int.Parse(_player_choose.Tag.ToString());
            game_board_array[row, col - 1] = -1;
        }
        
        
        clear_allowed_labels();
        enemy_move();
        refresh_allow();
        
        // For debugging only to show the visual of array
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 9; j++)
            {
                Console.Write(" " + game_board_array[i, j].ToString());
            }
            
            Console.WriteLine();
        }

    }

    void refresh_allow() // for ai not to use the player's allow movement
    {
        for (int i = 0; i < _enemy_allow.Length; i++)
        {
            _enemy_allow[i] = false;
        }
    }
    


    void clear_allowed_labels()
    {
        for (int i = 0; i < allow_position_to_move.Length; i++)
        {
            game_board_visual.Controls.Remove(allow_position_to_move[i]); // clear the labels that allow you to move
        }
    }

    void piece_click(object sender, EventArgs e)
    {
       _player_choose = (Button)sender;

       clear_allowed_labels();
       
       int row = game_board_visual.GetRow(_player_choose);
       int col = game_board_visual.GetColumn(_player_choose);

       
       show_legal_move(row, col);
       
    }


    void show_legal_move(int row, int col)
    {

        if (row != 0 && game_board_array[row - 1, col] == -1)// to prevent out of bounds
        {
            game_board_visual.Controls.Add(allow_position_to_move[0], col, row - 1);
            _enemy_allow[0] = true;
        }
        if (row != 7 && game_board_array[row + 1, col] == -1)
        {
            game_board_visual.Controls.Add(allow_position_to_move[1], col, row + 1);
            _enemy_allow[1] = true;
        }
        if (col != 0 && game_board_array[row, col - 1] == -1)  
        {
            game_board_visual.Controls.Add(allow_position_to_move[2], col - 1, row);
            _enemy_allow[2] = true;
        }
        if (col != 8 && game_board_array[row, col + 1] == -1)
        {
            game_board_visual.Controls.Add(allow_position_to_move[3], col + 1, row);
            _enemy_allow[3] = true;
        }
        
       
    }

    void enemy_move()
    {
        Random aiRand = new Random();
        Boolean aiNotMove = false;
        /*
         *  1. randomly pick a piece
         *  2. check the possible movement
         *  3. if it has no possible movement, go back to 1
         *  4. if it is possible, randomly pick the allowed move
         *  5. repeat(wait for user)
         *
         */
        
        while (!aiNotMove)
        {
            Button enemyPieceChosen = _button_enemy_player[aiRand.Next(0, 20)];
            int row = game_board_visual.GetRow(enemyPieceChosen);
            int col = game_board_visual.GetColumn(enemyPieceChosen);
          
            refresh_allow();
            show_legal_move(row, col);
            
            
            for (int i = 0; i < _enemy_allow.Length; i++)
            {
                int rand = aiRand.Next(0, 4);
                if (_enemy_allow[rand])
                {
                    
                    enemy_attempt_to_move(enemyPieceChosen,  game_board_visual.GetRow(allow_position_to_move[rand]),
                        game_board_visual.GetColumn(allow_position_to_move[rand]));
                    aiNotMove = true;
                    break;
                }
                
                
            
            }
            
        }


    }

   
    void enemy_attempt_to_move(Button enemyPieceChosen, int row, int col)
    {
        game_board_array[game_board_visual.GetRow(enemyPieceChosen), 
            game_board_visual.GetColumn(enemyPieceChosen)] = -1;
        game_board_array[row, col] = int.Parse(enemyPieceChosen.Tag.ToString());
        game_board_visual.Controls.Remove(enemyPieceChosen);
        game_board_visual.Controls.Add(enemyPieceChosen, col, row);
       
        clear_allowed_labels();
    }
 
    
    

    
    void spawn_pieces()
    {
        int[,] game_board_array =
        {
            {-1, -1, -1, -1, -1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1, -1, -1, -1, -1}
        };
        
        
      
        int piece = 0;
        spawn_player_piece(piece, game_board_array);
        spawn_enemy_piece(piece, game_board_array);

        this.game_board_array = game_board_array;
        
        OnClickListener(_button_array_player);
    

        

    }
    
    
    void spawn_player_piece(int piece, int[,] game_board_array){
        // for player
        for (int i = 5; i < 8; i++) // row
        {
            for (int j = 0; j < 9; j++) //col
            {
                if (piece == _button_array_player.Length)
                {
                    break;
                }
                
                game_board_array[i, j] = Int32.Parse(_button_array_player[piece].Tag.ToString());
                game_board_visual.Controls.Add(_button_array_player[piece], j, i);
                piece++;
            }


            if (piece == _button_array_player.Length)
            {
                break;
            }
        } 
    }

    void spawn_enemy_piece(int piece, int[,] game_board_array)
    {
        for (int i = 0; i < 3; i++) // row
        {
            for (int j = 0; j < 9; j++) //col
            {
                if (piece == _button_enemy_player.Length)
                {
                    break;
                }
                
                game_board_array[i, j] = Int32.Parse(_button_enemy_player[piece].Tag.ToString());
                game_board_visual.Controls.Add(_button_enemy_player[piece], j, i);
                piece++;
            }


            if (piece == _button_enemy_player.Length)
            {
                break;
            }
        } 

    }
    
    
    public static Button[] generate_buttons_player()
    {
        // 76, 42 size
        Button playerFlag = new Button();
        playerFlag.Text = "FLAG";
        playerFlag.Tag = 0;
        playerFlag.Size = new Size(76, 42);
        Button playerPrivate1 = new Button();
        playerPrivate1.Text = "^";
        playerPrivate1.Tag = 1;
        playerPrivate1.Size = new Size(76, 42);
        Button playerPrivate2 = new Button();
        playerPrivate2.Text = "^";
        playerPrivate2.Tag = 1;
        playerPrivate2.Size = new Size(76, 42);
        Button playerPrivate3 = new Button();
        playerPrivate3.Text = "^";
        playerPrivate3.Tag = 1;
        playerPrivate3.Size = new Size(76, 42);
        Button playerPrivate4 = new Button();
        playerPrivate4.Text = "^";
        playerPrivate4.Tag = 1;
        playerPrivate4.Size = new Size(76, 42);
        Button playerPrivate5 = new Button();
        playerPrivate5.Text = "^";
        playerPrivate5.Tag = 1;
        playerPrivate5.Size = new Size(76, 42);
        Button playerPrivate6 = new Button();
        playerPrivate6.Text = "^";
        playerPrivate6.Tag = 1;
        playerPrivate6.Size = new Size(76, 42);
        Button playerSergeant = new Button();
        playerSergeant.Text = "^^";
        playerSergeant.Tag = 2;
        playerSergeant.Size = new Size(76, 42);
        Button playerCaptain = new Button();
        playerCaptain.Text = "^^^";
        playerCaptain.Tag = 3;
        playerCaptain.Size = new Size(76, 42);
        Button player1stLeut = new Button();
        player1stLeut.Text = "1L";
        player1stLeut.Tag = 4;
        player1stLeut.Size = new Size(76, 42);
        Button player2ndLeut = new Button();
        player2ndLeut.Text = "2L";
        player2ndLeut.Tag = 5;
        player2ndLeut.Size = new Size(76, 42);
        Button playerColonel = new Button();
        playerColonel.Text = "Col";
        playerColonel.Tag = 6;
        playerColonel.Size = new Size(76, 42);
        Button playerLtColonel = new Button();
        playerLtColonel.Text = "LtCol";
        playerLtColonel.Tag = 7;
        playerLtColonel.Size = new Size(76, 42);
        Button player1General = new Button();
        player1General.Text = "*";
        player1General.Tag = 8;
        player1General.Size = new Size(76, 42);
        Button player2General = new Button();
        player2General.Text = "**";
        player2General.Tag = 9;
        player2General.Size = new Size(76, 42);
        Button player3General = new Button();
        player3General.Text = "***";
        player3General.Tag = 10;
        player3General.Size = new Size(76, 42);
        Button player4General = new Button();
        player4General.Text = "****";
        player4General.Tag = 11;
        player4General.Size = new Size(76, 42);
        Button player5General = new Button();
        player5General.Text = "*****";
        player5General.Tag = 12;
        player5General.Size = new Size(76, 42);
        Button playerSpy1 = new Button();
        playerSpy1.Text = ">_>";
        playerSpy1.Tag = 13;
        playerSpy1.Size = new Size(76, 42);
        Button playerSpy2 = new Button();
        playerSpy2.Text = ">_>";
        playerSpy2.Tag = 13;
        playerSpy2.Size = new Size(76, 42);
        
        Button[] button_array_player =
        {
            playerFlag,
            playerPrivate1,
            playerPrivate2,
            playerPrivate3,
            playerPrivate4,
            playerPrivate5,
            playerPrivate6,
            playerSergeant,
            playerCaptain,
            player1stLeut,
            player2ndLeut,
            playerColonel,
            playerLtColonel,
            player1General,
            player2General,
            player3General,
            player4General,
            player5General,
            playerSpy1,
            playerSpy2
        };

        return button_array_player;

    }
    
    public static Button[] generate_buttons_enemy()
    {
       
        // 76, 42 size
        Button enemyFlag = new Button();
        enemyFlag.Text = "FLAG";
        enemyFlag.Tag = 0;
        enemyFlag.Size = new Size(76, 42);
        Button enemyPrivate1 = new Button();
        enemyPrivate1.Text = "^";
        enemyPrivate1.Tag = 1;
        enemyPrivate1.Size = new Size(76, 42);
        Button enemyPrivate2 = new Button();
        enemyPrivate2.Text = "^";
        enemyPrivate2.Tag = 1;
        enemyPrivate2.Size = new Size(76, 42);
        Button enemyPrivate3 = new Button();
        enemyPrivate3.Text = "^";
        enemyPrivate3.Tag = 1;
        enemyPrivate3.Size = new Size(76, 42);
        Button enemyPrivate4 = new Button();
        enemyPrivate4.Text = "^";
        enemyPrivate4.Tag = 1;
        enemyPrivate4.Size = new Size(76, 42);
        Button enemyPrivate5 = new Button();
        enemyPrivate5.Text = "^";
        enemyPrivate5.Tag = 1;
        enemyPrivate5.Size = new Size(76, 42);
        Button enemyPrivate6 = new Button();
        enemyPrivate6.Text = "^";
        enemyPrivate6.Tag = 1;
        enemyPrivate6.Size = new Size(76, 42);
        Button enemySergeant = new Button();
        enemySergeant.Text = "^^";
        enemySergeant.Tag = 2;
        enemySergeant.Size = new Size(76, 42);
        Button enemyCaptain = new Button();
        enemyCaptain.Text = "^^^";
        enemyCaptain.Tag = 3;
        enemyCaptain.Size = new Size(76, 42);
        Button enemy1stLeut = new Button();
        enemy1stLeut.Text = "1L";
        enemy1stLeut.Tag = 4;
        enemy1stLeut.Size = new Size(76, 42);
        Button enemy2ndLeut = new Button();
        enemy2ndLeut.Text = "2L";
        enemy2ndLeut.Tag = 5;
        enemy2ndLeut.Size = new Size(76, 42);
        Button enemyColonel = new Button();
        enemyColonel.Text = "Col";
        enemyColonel.Tag = 6;
        enemyColonel.Size = new Size(76, 42);
        Button enemyLtColonel = new Button();
        enemyLtColonel.Text = "LtCol";
        enemyLtColonel.Tag = 7;
        enemyLtColonel.Size = new Size(76, 42);
        Button enemy1General = new Button();
        enemy1General.Text = "*";
        enemy1General.Tag = 8;
        enemy1General.Size = new Size(76, 42);
        Button enemy2General = new Button();
        enemy2General.Text = "**";
        enemy2General.Tag = 9;
        enemy2General.Size = new Size(76, 42);
        Button enemy3General = new Button();
        enemy3General.Text = "***";
        enemy3General.Tag = 10;
        enemy3General.Size = new Size(76, 42);
        Button enemy4General = new Button();
        enemy4General.Text = "****";
        enemy4General.Tag = 11;
        enemy4General.Size = new Size(76, 42);
        Button enemy5General = new Button();
        enemy5General.Text = "*****";
        enemy5General.Tag = 12;
        enemy5General.Size = new Size(76, 42);
        Button enemySpy1 = new Button();
        enemySpy1.Text = ">_>";
        enemySpy1.Tag = 13;
        enemySpy1.Size = new Size(76, 42);
        Button enemySpy2 = new Button();
        enemySpy2.Text = ">_>";
        enemySpy2.Tag = 13;
        enemySpy2.Size = new Size(76, 42);
        
        Button[] button_array_enemy =
        {
            enemyFlag,
            enemyPrivate1,
            enemyPrivate2,
            enemyPrivate3,
            enemyPrivate4,
            enemyPrivate5,
            enemyPrivate6,
            enemySergeant,
            enemyCaptain,
            enemy1stLeut,
            enemy2ndLeut,
            enemyColonel,
            enemyLtColonel,
            enemy1General,
            enemy2General,
            enemy3General,
            enemy4General,
            enemy5General,
            enemySpy1,
            enemySpy2
        };

        return button_array_enemy;

    }


}