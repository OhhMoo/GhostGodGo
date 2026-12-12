// The reader at the fictional June 1912 desk enters reconstructions. Each
// outcome stages a possible response to a recommendation. "documented" and
// the source notes describe the historical record. Deltas are [trust, office].
window.CircuitCases = [
  {
    id: 'doryo',
    title: 'A red mask goes to town',
    place: 'Sengakuji to Ekōin, Tokyo',
    year: '1870–71',
    art: 'meguro-pilgrims',
    motion: 'footsteps',
    opening: [
      'A long red nose comes straight at you. You step back. The man in the tengu mask goes by, then a little shrine, then so many flags you lose sight of both. They say Dōryō was once a monk and became one of those mountain spirits. Someone behind you has come to pray to him and would quite like you to duck.',
      'It takes the procession three days to cross Tokyo from Sengakuji to Ekōin. There are even acrobats. You can follow the flags to see who brought Dōryō here. Or you can slip back a year, to the house where a roomful of pilgrims had to decide where to take him.'
    ],
    approaches: [
      {
        label: 'Follow a pilgrim’s flag',
        body: 'You catch up with a flag just as the breeze lifts it. It belongs to a pilgrimage association. So does the next one. Look down from the flags and you can make out the same tengu fan on one costume after another. Try getting that many people dressed alike by accident.',
        memory: 'The little shrine traveled among the pilgrims’ own flags. You picked out matching tengu fans on their clothes.',
        echo: 'A guide holds up his flag again. From here you can see the line of pilgrims behind him.',
        source: 'Williams, The Other Side of Zen, p. 82, on the association flags, miniature shrine and fan designs in Yoshimori’s 1871 print.'
      },
      {
        label: 'Sit in on the pilgrims’ meeting',
        body: 'It’s 1870 and you’ve squeezed into Iseya Kahyōe’s house. Four leaders from the Yoyogi pilgrimage association have already asked Saijōji for the loan of Dōryō’s statue. The priests said yes. Now the leaders and guides gathered here choose Ekōin. People who usually make the trip out to the mountain will be able to pray in town.',
        memory: 'Four Yoyogi leaders asked to borrow the statue. Saijōji agreed, and the associations and guides chose Ekōin.',
        echo: 'At Ekōin you remember hearing this temple’s name in Iseya’s crowded house. Here are the people the pilgrims hoped to bring.',
        motion: 'paper',
        source: 'Williams, The Other Side of Zen, p. 82, on the request, Saijōji’s consent and the meeting in 1870.'
      }
    ],
    question: 'The pilgrims brought Dōryō within reach of people in Tokyo. What should the office do with their account?',
    source: 'Duncan Ryūken Williams, The Other Side of Zen (2005), pp. 77, 82.',
    url: 'https://doi.org/10.2307/j.ctv1fkgd77.9',
    documented: 'Saijōji’s priests changed Dōryō’s title from Daigongen to the Buddhist Daisatta during the separation of Buddhist and Shinto institutions, and the exhibition still drew crowds.',
    outcomes: {
      superstition: { action: 'Refer promises of answered prayers for investigation', scene: 'An inspector asks a pilgrim who promised her that Dōryō would grant her wish. She came to ask for something. Now she has to decide how much of that wish she wants a stranger to write down. The inspector waits with his brush ready.', source: 'Williams, pp. 77, 82, on prayers and the exhibition. The inquiry is imagined.', delta: [-2, 1] },
      religion: { action: 'Register the Yoyogi pilgrims alongside the temple', scene: 'A woman wants to help bring the statue back. Your entry gives her two places to start. She can ask the priests about the loan and the Yoyogi pilgrims about a place to hold it. An organizer makes room for her beside him.', source: 'Williams, p. 82, on the Yoyogi leaders’ request and Saijōji’s consent.', delta: [2, 1] },
      state: { action: 'Seek a government sponsor for a public rite', scene: 'The reviewer asks which office sent the procession. A guide tries again. The pilgrims asked and the temple agreed. The reviewer has heard him perfectly well. He still needs the name of a government office before he can accept the entry.', source: 'Williams, p. 82, on who organized and consented to the exhibition.', delta: [-1, -1] },
      folklore: { action: 'Archive the tengu masks as a local custom', scene: 'Your reader can pick out the red mask in the parade and find the account of big and little masks left at the mountain temple years earlier. A woman who gave a mask asks if you wrote down what she prayed for. You turn the page back. All you took down was its size.', source: 'Williams, p. 77, on Hara Masaoki’s 1839 account of donated masks and prayer, and p. 82 on the 1871 print. The donor is imagined.', delta: [1, 0] }
    }
  },
  {
    id: 'sekien',
    title: 'The bird in the woodblock',
    place: 'Ise province, from blocks first printed in Edo',
    year: '1805 reissue',
    art: 'tengu',
    motion: 'ink',
    opening: [
      'The bookseller covers the name in the corner with his thumb. You study the branches. There’s a beak in there. Follow it back and you find a feathered body perched in the tree, looking down at you. The bookseller lifts his thumb. Tengu. You wonder how long he let you stare before he took pity on you.',
      'Toriyama Sekien drew this bird for a book published in Edo in 1776. The copy in your hands is fresh off the blocks in Ise in 1805. Could you find the bird again if you lost your place? And how did an Edo bird come to be for sale here?'
    ],
    approaches: [
      {
        label: 'Find the bird without the bookseller',
        body: 'Another customer would like a look. You close the book and start again at the front. In the contents of the first volume, you run your finger past Kodama. Tengu comes next, just before Yamabiko. A few turns of the page and there’s that beak again. This time you get to cover the name with your thumb.',
        memory: 'In the first volume, Tengu sits between Kodama and Yamabiko in the contents. The name led you back to the bird.',
        echo: 'The book falls open at the contents. You still know which name will take you to the fork in the tree.',
        source: 'Sekien, Japandemonium Illustrated, trans. Yoda and Alt, pp. 6, 10. Foster, Pandemonium and Parade, pp. 55–57.'
      },
      {
        label: 'See what the publisher bought',
        body: 'You go round to the printer’s side of the bench. Lift the sheet and the tengu comes away with it, every feather in place. The perch stays in the wood, ready for the next impression. Naganoya Kankichi bought the old blocks. That branch can earn its keep in Ise now.',
        memory: 'Naganoya Kankichi acquired the blocks in Ise in 1805. The same engraved bird could go on sale again.',
        echo: 'When another copy opens on the counter, you recognize the branch that stayed behind on the block.',
        art: 'artisans', motion: 'paper',
        source: 'National Diet Library, record 000007312562, call number 辰-23. Yoda and Alt, introduction, p. x.'
      }
    ],
    question: 'Someone looking up “tengu” could end up at a shrine or a bookstall. Where should your entry take them?',
    source: 'Sekien, Gazu Hyakki Yagyō, National Diet Library PID 2553975, image 10. Yoda and Alt, pp. x, 6, 10.',
    url: 'https://dl.ndl.go.jp/pid/2553975/1/10',
    documented: 'Naganoya Kankichi acquired the blocks in 1805, and the surviving reissue preserves the Tengu plate without identifying a buyer or a use in worship.',
    outcomes: {
      superstition: { action: 'Investigate what buyers believe about the bird', scene: 'A buyer has her finger on the page when you ask what powers she thinks the picture has. She lets the cover fall. The bookseller thinks you’ve cost him a sale. You still have to find somebody willing to answer your question.', source: 'Sekien, NDL PID 2553975, image 10. Foster, pp. 55–57, on Sekien’s pictures and their readers.', delta: [-2, 0] },
      religion: { action: 'Ask who uses this picture in worship', scene: 'A pilgrim brings you a picture of Dōryō. He stands on a white fox. She puts it beside your bird in its tree and waits while you look at their feet. She can tell you whom she came to worship. You still need a witness for the book.', source: 'Williams, The Other Side of Zen, pp. 62–63, fig. 4, and Sekien, NDL image 10.', delta: [1, -1] },
      state: { action: 'Recommend the tengu for public worship', scene: 'The district officer sends back a perfectly reasonable question. Who authorized the worship of this tengu? You can give him the name of the artist. You can even give him the name of the publisher. He waits for a third name.', source: 'NDL, record 000007312562, and PID 2553975, image 10, on the book’s publication and caption.', delta: [-1, -2] },
      folklore: { action: 'Index the plate in the Edo and Ise editions', scene: 'A reader asks for the bird with the beak in the branches. From your entry the bookseller can tell which book she wants and why two copies have different dates. Whether she’s buying it to give someone a fright is her own affair.', source: 'Yoda and Alt, pp. x, 6, 10, on the reissue, contents and plate.', delta: [1, 2] }
    }
  },
  {
    id: 'satsuma',
    title: 'A name to carry out',
    place: 'Satsuma domain, southern Kyushu',
    year: 'Sixth month, 1869',
    art: 'memorial-tablet',
    motion: 'footsteps',
    opening: [
      'You reach the temple door as a surveyor comes out. He turns sideways to get past you. In his hands is a mortuary tablet with a dead person’s name and Buddhist title on it. Satsuma has ordered the temple pulled down. The surveyor has orders to take good care of what he’s carrying.',
      'The tablets are to go into shrines. You’d like to be able to tell a family where to find theirs. For one family, the ruling Shimazu, you can follow the trail. Or you can turn back to the kind of survey that got a hall marked for closing in the first place.'
    ],
    approaches: [
      {
        label: 'Look for the Shimazu family’s old names',
        body: 'By the end of 1869 the Shimazu have moved their memorial services to Tsurugake Shrine. You kneel beside a family gravestone. Run your hand beneath the new lettering and you can feel where the stone was cut back to make room. On some of these stones a chisel went through the old Buddhist name.',
        memory: 'The Shimazu moved their services to Tsurugake Shrine. Some of their gravestones carry new titles where Buddhist names were cut away.',
        echo: 'A visitor begins her question with her father’s Buddhist name. You remember the chisel marks on the stone.',
        source: 'Ketelaar, Of Heretics and Martyrs in Meiji Japan, pp. 60–61.'
      },
      {
        label: 'Visit a hall the surveyors called empty',
        body: 'For this you need to go back to Mito. Its earlier temple closures impressed Ichiki, the man surveying in Satsuma. Stand in one of Mito’s little halls on an ordinary day and you might have the place to yourself. Come on a festival day and a traveling priest is there to hold the service. On which visit would you like the surveyor to take his count?',
        memory: 'In Mito, a hall could stand empty between festivals and still receive a traveling priest. Satsuma’s surveyor Ichiki admired the earlier closures.',
        echo: 'A visitor asks if you wrote down who came on festival days. You remember how quiet the hall in Mito could be between visits.',
        motion: 'mist',
        source: 'Ketelaar, pp. 49–50, 55, on Mito’s closures and their influence on Ichiki in Satsuma.'
      }
    ],
    question: 'A family could look up the old temple in your file. What will they find there about their dead?',
    source: 'James Edward Ketelaar, Of Heretics and Martyrs in Meiji Japan (1990), pp. 49–50, 55, 60–61.',
    url: 'https://doi.org/10.1515/9780691221892-004',
    documented: 'Satsuma ordered surveyors to preserve mortuary tablets for transfer and the Shimazu moved their own services to Tsurugake Shrine, while the destination of any one village family’s tablet remains unknown.',
    outcomes: {
      superstition: { action: 'File Satsuma’s ban on the Buddhist festival of Obon', scene: 'A daughter looking for her mother’s tablet reads your entry twice. It explains why the family had to give up its Obon observance. She turns the sheet over, hoping for directions to the tablet. The back is blank.', source: 'Ketelaar, pp. 59–61, on Satsuma’s ban on Obon and its arrangements for ancestral rites.', delta: [-2, 1] },
      religion: { action: 'Find the priests and record whom they served', scene: 'A son remembers how his father’s Buddhist name sounded when the priest said it aloud. He wants your help finding that man. The surveyor wants to know why you’re trying to find a priest for a temple he had orders to close.', source: 'Ketelaar, pp. 55–60, on Satsuma’s suppression, the clergy and the tablet order.', delta: [2, -2] },
      state: { action: 'File the transfer under public shrine rites', scene: 'A shrine attendant can put his finger on the line that authorized him to receive the tablets. A family waiting behind him has a harder question. They know the old temple and a Buddhist name. Which shrine did their particular tablet go to?', source: 'Ketelaar, pp. 60–61, on the transfer order and the arrangements for the Shimazu family.', delta: [-1, 2] },
      folklore: { action: 'Collect the old memorial names and family customs', scene: 'A grandmother sounds out a Buddhist name for you until you can say it back to her. Her grandson asks why they ever stopped using it. He can find the name under family customs. To find the people who ordered the move, he’ll need another file.', source: 'Ketelaar, pp. 59–61, on who ordered the changes to ancestral rites and titles.', delta: [1, -1] }
    }
  },
  {
    id: 'sogoro',
    title: 'The petitioner’s ghost',
    place: 'Hiratsuka, with an Edo stage print',
    year: '1878',
    art: 'sogoro-kuniyoshi-ghost',
    motion: 'flame',
    opening: [
      'The lord in the picture has a good grip on his sword. Above his shoulder hangs a blue face. You have a much better view of it than he does. In this Edo actor print from 1851, the ghost is Sakura Sōgorō, a man remembered for taking a tax complaint to the shogun.',
      'Now you’re in Hiratsuka in 1878, where a protest leader has built a shrine to worship that same petitioner. Before you step up to it, there’s an older telling you can follow. Do you go with Sōgorō to deliver the complaint, or stay to hear what his wife has to say when their sons are condemned?'
    ],
    approaches: [
      {
        label: 'Wait under the bridge with Sōgorō',
        body: 'In the Aizu-Wakamatsu telling, Sōgorō waits under a bridge with a six-foot bamboo pole. Here comes the shogun. Sōgorō slips the petition into the tip and reaches up toward the shogun’s palanquin. The attendants grab the paper. Inside it, six men speak for 136 villages about taxes they can scarcely pay. Sōgorō is still within reach when the order comes to arrest him.',
        memory: 'In one telling, Sōgorō uses a bamboo pole to deliver a tax petition from 136 villages to the shogun’s attendants.',
        echo: 'At the shrine you remember the paper on the end of that bamboo pole and the six names listed there.',
        art: 'sogoro-1878-title', motion: 'paper',
        source: 'Aizu-Wakamatsu manuscript in Walthall, “The Sakura Sogoro Story,” pp. 57–58.'
      },
      {
        label: 'Listen to O-San speak for her sons',
        body: 'In the farewell picture, you can see Sōgorō’s family watching him leave. The Aizu-Wakamatsu manuscript takes you on to the execution ground. After their four sons are killed, O-San turns to her husband. Even if she has to be born again five hundred years from now, she means to avenge them. Sōgorō hears her out and agrees. You know whose voice you heard first.',
        memory: 'In the Aizu-Wakamatsu manuscript, O-San vows to avenge her four sons, even in a life five hundred years hence.',
        echo: 'Someone by the shrine knows the picture of the blue-faced man. You remember the mother whose voice carried across the execution ground.',
        art: 'sogoro-yoshiiku-farewell',
        source: 'Walthall, pp. 63–66. Yoshiiku, Asakura Tōgo ichidaiki (1855), NIJL 200014718, image 17.'
      }
    ],
    question: 'A protest leader chose this petitioner to worship. How should a reader find the shrine at Hiratsuka?',
    source: 'Anne Walthall, “The Sakura Sogoro Story,” Peasant Uprisings in Japan (1991), pp. 35–37, 57–58, 63–66, 242 n. 6.',
    url: 'https://press.uchicago.edu/ucp/books/book/chicago/P/bo3655518.html',
    documented: 'Walthall records that a Hiratsuka protest leader built the shrine in 1878 and gives no founder’s name or ruling on its registration.',
    outcomes: {
      superstition: { action: 'Flag appeals to a vengeful spirit for inquiry', scene: 'An inspector asks a visitor whether he expects Sōgorō to curse anyone. The man came because his own village is trying to get a complaint heard. He looks at the brush in the inspector’s hand and decides to tell you about the taxes on the walk home.', source: 'Walthall, pp. 35–37, 57–58, on the grievance, protesters and petition. The visitor is imagined.', delta: [-2, 1] },
      religion: { action: 'Enter the shrine and its founder under worship', scene: 'A woman asks where she can pay her respects. There it is in your entry, Hiratsuka, with a note that a protest leader built the shrine. Her brother, who spent the morning looking through the protest files, wishes he had come to you first.', source: 'Walthall, p. 37 and p. 242 n. 6, on the protest leader’s shrine.', delta: [2, 0] },
      state: { action: 'Propose a public memorial to Sōgorō’s loyalty', scene: 'At the proposed dedication a speaker praises a loyal subject who took his troubles to the shogun. A listener waits for him to finish. She’d like to know what happened to the boys whose father did exactly what the speaker has just praised.', source: 'Walthall, pp. 35–37, 63–66, on retellings of the petition and the punishment of the family.', delta: [-1, -1] },
      folklore: { action: 'Keep the petition story and O-San’s vow together', scene: 'A teller comes looking for Sōgorō’s curse and leaves with a part for O-San. He rehearses the vow outside until someone asks him to move a little farther from the shrine. She’s trying to pray.', source: 'Walthall, pp. 37, 63–66, on the shrine and the wife’s vow in one manuscript.', delta: [1, 0] }
    }
  },
  {
    id: 'kokkuri',
    title: 'Whose hand tipped the tray?',
    place: 'Shinagawa, Tokyo, in an Osaka manual',
    year: '1886–87',
    art: 'kokkuri',
    motion: 'flame',
    opening: [
      'One hand each on a three-legged tray. Someone has a question for it. Your wrist is beginning to ache when the rim dips. Everyone looks at the tray. You look at the hand next to yours. Its owner is looking at you.',
      'You’ve stepped into a game described by Kojima Hyakuzō in an Osaka booklet from 1886. He says geisha in Shinagawa call the game kokkuri and give a fox or a tanuki credit for moving the tray. In English on his cover are the words Human Electricity. Inside, he tells you where to put your other hand.'
    ],
    approaches: [
      {
        label: 'Put your other hand on the tray',
        body: 'Kojima would put that first tilt down to a tired arm. You follow his directions and lay both hands on the tray so your fingers touch your neighbors’. Now, he says, electricity in your bodies will make it move. You turn the page to find out how. It seems Kojima would like to know that too.',
        memory: 'Kojima blamed a one-handed tilt on fatigue, then taught a two-handed game with touching fingers and called it human electricity.',
        echo: 'Around the tray again, two players bring their fingers together just as Kojima showed you.',
        source: 'Michael Dylan Foster, Pandemonium and Parade, p. 107, on Kojima’s manual.'
      },
      {
        label: 'See if you can wish it to one side',
        body: 'Pick an edge. Imagine it dipping. When you feel the weight shift under your fingertips, try to remember the instant you decided to push. The Buddhist reformer Inoue Enryō takes up that puzzle in 1887. He thinks a player expecting an answer can move a hand without knowing it. He leaves you watching your own fingers as closely as your neighbor’s.',
        memory: 'In 1887 Enryō argued that players who expected a result could move the tray themselves without noticing.',
        echo: 'This time you catch yourself watching for the tilt before anyone has even asked a question.',
        motion: 'ink',
        source: 'Foster, pp. 98–101, on Enryō’s explanation of expectation and unconscious movement.'
      }
    ],
    question: 'A reader comes looking for an explanation and leaves knowing how to play. What should the office pass along about the tray?',
    source: 'Michael Dylan Foster, Pandemonium and Parade (2009), pp. 94, 98–101, 104–107.',
    url: 'https://www.ucpress.edu/books/pandemonium-and-parade/pdf',
    documented: 'A popular kokkuri book separate from Kojima’s ran through at least three printings, and a later edition took a swipe at a learned monk who had heard about the craze too late.',
    outcomes: {
      superstition: { action: 'Warn against taking the tilt as an oracle', scene: 'A customer comes to the bookstall with a copy of your warning. Until this morning he had never heard of a tray that told fortunes. Does the bookseller happen to have anything that tells you how to try it? The bookseller does.', source: 'Foster, pp. 94, 104–107, on popular printings and instructions for play. The warning is imagined.', delta: [-1, 2] },
      religion: { action: 'Ask the players if they have a rite to register', scene: 'A Shinagawa player listens while you explain what you need for the religious register. She wonders what you make of the tray yourself and offers you a place. If you take your turn, you might finally hear someone at this table explain the game in her own words.', source: 'Foster, p. 107, on Kojima’s account of the Shinagawa geisha. The player’s invitation is imagined.', delta: [1, -1] },
      state: { action: 'Teach Enryō’s explanation as a public lesson', scene: 'An instructor asks the class to pick a direction in their minds and watch what their hands do. A pupil has brought Kojima’s booklet. She holds up the cover and asks where the electricity comes in. By now every hand in the room is off the tray.', source: 'Foster, pp. 98–101, 107, on Enryō’s account and the explanation on Kojima’s cover.', delta: [0, 1] },
      folklore: { action: 'Archive the ways people played and who described them', scene: 'Two friends borrow your notes to settle how many hands each player gets to use. They find both versions and decide to try each. When they get to the fox, one friend spots Kojima’s name beside the account. She’d like to hear what the women in Shinagawa would call this round.', source: 'Foster, pp. 104–107, on variant descriptions, instructions and Kojima’s attribution.', delta: [2, 0] }
    }
  },
  {
    id: 'fox',
    title: 'What five yen could buy',
    place: 'Shimane Prefecture',
    year: 'Case published in 1892',
    art: 'foxfires',
    motion: 'flame',
    opening: [
      'The young woman has a hand pressed to her belly. You draw a stool a little closer so you can hear. When she explains the pain, the first thing you have to understand is who owes whom five yen.',
      'Her father borrowed the money from the people next door. He never paid it back. She believes they sent a fox to make her sick. Across the room, Doctor Shimamura Shun’ichi dips his brush. It’s his account of her that you’ll be able to read in 1892.'
    ],
    approaches: [
      {
        label: 'Stay beside her for the part about the loan',
        body: 'You nearly write that the fox came over from next door. Read that line back. The woman believes the neighbors sent it, and others around her agree. You add the words that tell whose account this is. What would the people on the other side of the wall say? Shimamura never tells you.',
        memory: 'According to Shimamura, the woman and people around her linked her pain to five yen her father owed the neighbors.',
        echo: 'A reader asks whether the neighbors ever came to collect. You turn to the part about the five yen and look for their side of it.',
        source: 'Shimamura’s 1892 report, pp. 981–82, summarized by Susan L. Burns, “Constructing the National Body,” p. 39.'
      },
      {
        label: 'Look over the doctor’s shoulder',
        body: 'There’s the word Shimamura uses for her pain. “Hysteria,” a diagnosis of his time. You lay his report beside the Shimane health survey from 1885 and look for foxes. There they are, among disorders of the brain. You could find this woman by looking under illness. Where would you look for her father?',
        memory: 'Shimamura diagnosed the woman with what he called hysteria, and an 1885 Shimane survey counted fox possession among disorders of the brain.',
        echo: 'Someone points to the diagnosis in your note. You can still picture the hand she held against her belly while the doctor wrote.',
        motion: 'ink',
        source: 'Burns, p. 39. Josephson, The Invention of Religion in Japan, pp. 184–85.'
      }
    ],
    question: 'Which part of the woman’s account should someone act on?',
    source: 'Shimamura Shun’ichi (1892), pp. 981–82, in Susan L. Burns, “Constructing the National Body” (2000), p. 39. Josephson (2012), pp. 183–85.',
    url: 'https://home.uchicago.edu/~slburns/page1/assets/burns_nationwork.pdf#page=21',
    documented: 'Shimamura reported the pain, the family debt, the accusation and his own diagnosis. The consultation is staged here. The neighbors’ reply and the outcome of her illness are unknown.',
    outcomes: {
      superstition: { action: 'Challenge the accusation and ask about her pain', scene: 'A visitor starts to point out the house he believes sent the fox. You lower his hand. He can fetch someone to see about her pain. On his way out he asks what to say if the woman brings up the loan again. Your referral ends at her symptoms.', source: 'Burns, p. 39, on the accused neighbors, debt, pain and diagnosis.', delta: [1, 2] },
      religion: { action: 'Ask whom the family turned to for help', scene: 'You pull up another stool. If the family did call on a ritual practitioner, there’s room for that person to sit and explain. The clerk who comes to collect your report lifts his brush. He needs a name. The only one you can give him is the doctor’s.', source: 'Burns, p. 39, on Shimamura’s report. Josephson, pp. 183–85, on competing responses to fox possession.', delta: [1, -1] },
      state: { action: 'Bring the notice about Fushimi Inari’s rank', scene: 'A man unfolds your notice and begins to explain the imperial rank of Fushimi Inari Shrine. When he finishes, someone asks how far it is from here. You could find the shrine on a map. The door the woman pointed out is a few steps away.', source: 'Josephson, pp. 183–85, on Fushimi Inari’s rank. Burns, p. 39, on the household accusation.', delta: [-2, 0] },
      folklore: { action: 'Keep her account of how the fox came', scene: 'A collector reads the story aloud and gets the debt exactly right, down to the five yen. Halfway through, a listener leans over to ask which house the neighbors lived in. You hadn’t expected anyone to want directions.', source: 'Burns, p. 39, on the claim preserved through Shimamura’s medical account.', delta: [-1, 1] }
    }
  },
  {
    id: 'tono',
    title: 'A hand under the trough',
    place: 'Shinya household, Kogarase River, Tōno',
    year: 'Tale printed in 1910',
    art: 'kappa',
    motion: 'rain',
    opening: [
      'The horse is home. Its trough is upside down in front of the Shinya stable. Someone in the household lifts one end just far enough for you to get a look. A hand reaches out. You find you’d rather be standing on the other side of the horse.',
      'It’s a kappa, a creature from the river, and the horse has dragged it all the way here. Sasaki Kyōseki told Yanagita Kunio stories on evening visits beginning around 1909. Open Yanagita’s 1910 book to tale 58 and here you are, with a village gathering around the thing under the trough.'
    ],
    approaches: [
      {
        label: 'Go back to the pool with the horse',
        body: 'Start a little earlier. A child takes the horse down to cool off in a pool of the Kogarase River, then slips away to play. The kappa gets hold of the horse and pulls toward deep water. It must have quite a grip. The horse bolts and drags the kappa all the way back to the stable. Now you know why the hand under the trough is wet.',
        memory: 'In tale 58 the child goes off to play, and the horse drags the kappa home from the Kogarase River.',
        echo: 'Someone telling it back to you has the child watching from the bank. You remember where the child had gone when the kappa took hold.',
        source: 'Yanagita, Tōno monogatari (1910), tale 58, opening.'
      },
      {
        label: 'Stay until they lift the trough',
        body: 'The villagers could kill it. They talk it over. There’s a way the creature can go home alive, if it agrees to leave the horses alone. Listen closely here. Every horse in the village gets the benefit of the bargain. And the kappa? Last anyone heard, it was living in the pool at Aizawa Falls.',
        memory: 'In tale 58 the villagers release the kappa on its promise to spare every village horse.',
        echo: 'Someone tells the ending with just the Shinya horse safe. You remember the rest of the village getting a rather good bargain that day.',
        motion: 'mist',
        source: 'Yanagita, Tōno monogatari, tale 58, conclusion.'
      }
    ],
    question: 'What should another reader know about the promise at the trough?',
    source: 'Yanagita Kunio, Tōno monogatari (1910), original preface and tale 58, from Sasaki Kyōseki. First edition, NDL PID 767944.',
    url: 'https://www.aozora.gr.jp/cards/001566/files/52504_49667.html#midashi5900',
    documented: 'Tale 58 identifies the household and the river and gives the terms of release, while leaving the encounter undated and naming no eyewitness.',
    outcomes: {
      superstition: { action: 'Ask who actually saw the hand', scene: 'You stop the teller just as the trough comes up. Who saw the hand? Everyone looks at the person beside them. The teller shuts the book on his finger. By the time you let him finish, the child who wanted to know if the kappa lived has gone home.', source: 'Yanagita, tale 58, on the discovery, deliberation and release.', delta: [-2, 1] },
      religion: { action: 'Ask how people keep the bargain today', scene: 'A visitor has brought a calendar. What day do people take offerings to the pool? You read him the promise all the way through. The kappa gives the villagers its word about their horses. He waits for you to turn to the ceremony. You’re already at the next tale.', source: 'Yanagita, tale 58, terms of the promise and report of the move to Aizawa Falls.', delta: [1, -1] },
      state: { action: 'Send horse keepers a lesson about the pool', scene: 'A horse keeper takes your notice down to the water to read. Keep the horses out of the pool? Stay with them when they drink? He turns it over. All he can find is a very clear instruction for what to do if he happens to be a kappa.', source: 'Yanagita, tale 58, on the location and who made the promise.', delta: [0, -1] },
      folklore: { action: 'Pass on the bargain with Sasaki’s name', scene: 'You lend the book to someone who knows a river story of her own. She reads Sasaki’s ending aloud. Aizawa Falls! Hers finishes at a different pool. She pulls her stool up beside yours and starts at the beginning so you can hear where the two horses part company.', source: 'Yanagita, original preface and tale 58, on Sasaki and the recorded version.', delta: [2, 1] }
    }
  },
  {
    id: 'shrine',
    title: 'The shrine with two dates',
    place: 'Niinohigashi village, Shōhoku district, Okayama',
    year: '1879',
    art: 'register',
    motion: 'ink',
    opening: [
      'How old is Futamatsu Shrine? You open the Shōhoku district register to Niinohigashi village. There’s the name. There are the measurements of the buildings. You have enough figures to tell a carpenter how big to make the place. As for the year people founded it, the entry says that’s unknown.',
      'Just below, you spot a date. The second month of 1873. The person making a fresh copy has spotted it too. His brush hovers over the space for the founding year. You have just enough time to put a finger on his sleeve.'
    ],
    approaches: [
      {
        label: 'Read him the rest of the line',
        body: 'He keeps the brush poised while you read. In that second month Hōjō Prefecture gave Futamatsu the rank of village shrine. He moves his wrist a little and writes the date beside its rank. You can let go of his sleeve now. The people who first came here to pray could have come long before that.',
        memory: 'Hōjō Prefecture approved village-shrine rank in the second month of 1873 and the entry calls the founding year unknown.',
        echo: 'A reader looks up from 1873 and asks how old the shrine would be today. You put your finger on the words that came after the date.',
        source: 'Shōhoku District Shrine Register, November 1879, image 3, history field of 二松神社.'
      },
      {
        label: 'Turn the book over and check the cover',
        body: 'There’s another date on the cover. November 1879. You slip a finger between the leaves to keep your place and read on. The Home Ministry wanted the district to describe its shrines as they stood in June. Now you have one month for the survey, one for the volume, and still no year for whoever put up that first building.',
        memory: 'The November 1879 volume records conditions in June under a Home Ministry directive.',
        echo: 'The next reader wants to sketch the buildings as they stood in November. You keep the cover open long enough for her to see the word June.',
        motion: 'paper',
        source: 'Okayama Prefectural Library, M2004093016450042440, cover description and image 3.'
      }
    ],
    question: 'What should the next visitor be able to learn from this page?',
    source: 'Okayama Prefectural Library, Shōhoku District Shrine Register, November 1879, M2004093016450042440, cover and image 3.',
    url: 'https://adeac.jp/okayama-pref-digioka/catalog/M2004093016450042440',
    documented: 'The Futamatsu entry records building dimensions, the 1873 approval of village-shrine rank, and an unknown founding date. The copyist with the hovering brush is imagined.',
    outcomes: {
      superstition: { action: 'Ask who has a complaint before sending an inspector', scene: 'An inspector asks which door he should knock on first. You open the register between you. You can show him the name of a shrine and the size of a building. When he asks who came to report harm, you have to tell him the register gives no name. He sets his hat back down.', source: 'Shōhoku District Shrine Register, image 3, Futamatsu building and history fields.', delta: [1, -1] },
      religion: { action: 'Walk to the shrine with someone who worships there', scene: 'A villager leads you along the path she takes when she comes to pray. Halfway there she pauses and starts explaining why she comes. She keeps talking all the way to the door. Back at your desk, you tuck a loose sheet into the book beside the dimensions.', source: 'Shōhoku District Shrine Register, image 3, scope of the district entry.', delta: [2, 0] },
      state: { action: 'Copy the rank and the prefecture that approved it', scene: 'The district officer can find Futamatsu at once in your inventory of village shrines. He copies down its rank and shuts the book. A girl waiting at his elbow wants to know if the shrine was there when her grandmother was small. He opens the book again.', source: 'Shōhoku District Shrine Register, image 3, village-shrine rank and unknown foundation.', delta: [0, 2] },
      folklore: { action: 'Ask who remembers the shrine’s beginning', scene: 'You take a clean sheet into the village. A grandfather can tell you how old the shrine seemed when he was a boy. His daughter wants to work out a year from that. He thinks for a while, then asks you to write down just what he remembers. You leave room beneath it.', source: 'Shōhoku District Shrine Register, image 3, the unfilled chronology of the foundation.', delta: [1, -1] }
    }
  },
  {
    id: 'mediums',
    title: 'A name on the notice',
    place: 'Tokyo, with a second notice from Aomori',
    year: '1873–74',
    art: 'calligraphy',
    motion: 'paper',
    opening: [
      'You’ve come close enough to read the notice over a woman’s shoulder. Her lips move over one word. Kuchiyose. Calling the dead to speak. A second word names the women a family might go to for that service. Ichiko. The reader steps aside to let you finish.',
      'It’s January 19, 1873. Four days ago the Ministry of Doctrine issued its ban. Today Tokyo repeats it. By the time you turn around, the woman is halfway down the street. You know what the authorities call a medium. You never got to ask what brought this reader to the notice.'
    ],
    approaches: [
      {
        label: 'Find out what a Tokyo officer was told to do',
        body: 'Go on six months. Now you have a sheet meant for the police. An officer who finds someone doing this work is to investigate and bring the case to court. You turn the sheet over, hoping to follow a woman through the courthouse door. This is an instruction to the officer. Her case would take another sheet.',
        memory: 'Six months after the ministry’s ban, Tokyo police received instructions to investigate and refer cases to court.',
        echo: 'Someone asks what the judge decided. You unfold the police instructions and read the last step aloud. They take you as far as the courthouse door.',
        source: 'Josephson, The Invention of Religion in Japan, pp. 178–81. Tokyo notice no. 19, archive item 636572.'
      },
      {
        label: 'Listen for the name people used in Aomori',
        body: 'You take the road north. It’s June 5, 1874. In Aomori you find the word itako in another order. The women still travel from village to village, the officials say. Keep reading past the part about the road. The same officials want them arrested as soon as they are found.',
        memory: 'On June 5, 1874, Aomori officials named itako among the traveling practitioners they wanted arrested.',
        echo: 'You hear itako again and remember where you first met the word. You heard it from the officials who wanted those women arrested.',
        motion: 'footsteps',
        source: 'Aomori order of June 5, 1874, in Josephson, p. 181.'
      }
    ],
    question: 'How will you describe a medium whose work reaches you in a prohibition?',
    source: 'Jason Ānanda Josephson, The Invention of Religion in Japan (2012), pp. 178–81. Ministry proclamation of Jan. 15 and Tokyo notice no. 19 of Jan. 19, 1873.',
    url: 'https://www.digital.archives.go.jp/item/1385244',
    documented: 'The notices name practices and practitioners. Aomori’s 1874 order called for arrests. They record neither a particular conviction nor a client’s account. The reader on the Tokyo street is imagined.',
    outcomes: {
      superstition: { action: 'Give the police the list of prohibited acts', scene: 'An officer folds your list small enough to carry inside his coat. In the lane, someone on the way to see a medium spots him and walks on past the door. The officer knows the word for calling the dead. He’ll go home without hearing whom that person misses.', source: 'Josephson, pp. 178–81, on kuchiyose, the Tokyo police and Aomori’s arrest order.', delta: [-2, 2] },
      religion: { action: 'Make room for a medium to describe her work', scene: 'A woman takes the seat you’ve set out. You ask what people come to her for. She looks at the empty line for her name, then asks who else gets to see the book. The arrest order is still pinned up outside. You set the brush down so she can decide whether to stay.', source: 'Josephson, pp. 178–81, especially Aomori’s order on p. 181.', delta: [1, -2] },
      state: { action: 'Have the ministry’s rule read aloud', scene: 'You read the ministry’s terms to a group in Aomori. One listener is waiting to hear itako, the word she knows from home. You finish. Only when someone unfolds the prefecture’s own order does she turn and take her sister’s hand.', source: 'Josephson, pp. 178–81, comparing the ministry’s wording with Aomori’s terms.', delta: [-1, 1] },
      folklore: { action: 'Keep the local names with the orders that used them', scene: 'A pupil copies itako out of your book for a lesson on local customs. He likes the part about traveling from village to village. You ask him to read the next line aloud. He slows down at the order to arrest the travelers, then goes back for another sheet.', source: 'Josephson, p. 181, local terminology, itinerancy and the call for arrests.', delta: [1, 0] }
    }
  },
  {
    id: 'goryo',
    title: 'Four gates and six empty seats',
    place: 'Shinsen’en garden, Kyoto',
    year: '863 rite, recorded in 901',
    art: 'gion-festival',
    motion: 'footsteps',
    opening: [
      'You hear the drums before you can see into Shinsen’en. People are pouring through all four garden gates. A man in front moves his shoulder and for a moment you can see six empty seats. Nobody takes them. The places are for the dead.',
      'An epidemic has swept the capital. The court has arranged this goryō-e, a rite to soothe aggrieved spirits, and a Buddhist monk has come to teach. You can edge closer to hear him or stay here with the people trying to get a look.'
    ],
    approaches: [
      {
        label: 'Edge closer to hear the monk',
        body: 'Up close you can hear the monk expounding scripture for the six departed. A latecomer whispers a question in your ear. Who’s in charge here? You start to point at the monk. Then you spot Fujiwara no Mototsune among the officials the court has sent to oversee the rite. You have to ask what the latecomer wants to know.',
        memory: 'A Buddhist monk expounded scripture for the six departed, and court officials including Fujiwara no Mototsune oversaw the rite.',
        echo: 'Someone behind you wants the name of the man speaking. This time you wait for him to point. A monk’s voice carries a long way across a garden.',
        source: 'Nihon sandai jitsuroku, book 7, entry for Jōgan 5/5/20, pp. 112–13 in Kokugakuin’s source edition.'
      },
      {
        label: 'Stay with the crowd at the gate',
        body: 'You make yourself thin to let a family squeeze past. Anybody in the city can come in today because the court has opened the gates. Now turn ahead two years. You want to invite these same neighbors to hold a goryō-e of your own. Under the order issued in 865, even the people already standing beside you would need the court’s leave to assemble for it.',
        memory: 'The court opened all four gates in 863, and an order in 865 required permission for private goryō-e gatherings.',
        echo: 'At the gate a woman asks whether her neighbors could put on a rite nearer home. You remember letting a family squeeze past, and who had given them leave to come in.',
        motion: 'mist',
        source: 'Heian ibun, vol. 2, document 489, discussed in McMullin, p. 290 n. 43. Nihon sandai jitsuroku, Jōgan 5/5/20, pp. 112–13.'
      }
    ],
    question: 'What made it possible for this crowd to gather around the dead?',
    source: 'Nihon sandai jitsuroku (901), book 7, Jōgan 5/5/20, pp. 112–13. Neil McMullin, “On Placating the Gods and Pacifying the Populace” (1988), pp. 288–91.',
    url: 'https://d-museum.kokugakuin.ac.jp/jingi/su/shiryo/dummy.html',
    documented: 'The court chronicle, completed in 901, places the 863 rite at Shinsen’en, before the later Gion shrine-temple complex. An 865 order required permission for private goryō-e. The spectators you meet are imagined.',
    outcomes: {
      superstition: { action: 'Ask what links the six dead to the epidemic', scene: 'You ask a woman leaving the garden whether she thinks the dead caused the sickness. She glances back at the seats. She had hoped to come quietly and have a little time to grieve. While you try to frame the question another way, she slips through the gate.', source: 'Nihon sandai jitsuroku, Jōgan 5/5/20, pp. 112–13, on the epidemic, rite and admission.', delta: [-2, 0] },
      religion: { action: 'Write down what the monk did for the dead', scene: 'A listener comes looking for the scripture she heard in the garden. You find the passage about the monk and let her copy it. She’d like to gather the neighbors to hear it too. She turns your sheet over, looking for the person who could let them in.', source: 'Nihon sandai jitsuroku, Jōgan 5/5/20. Heian ibun, vol. 2, doc. 489.', delta: [1, 0] },
      state: { action: 'Keep the court’s permission with the account of the rite', scene: 'An organizer sits down to write for permission. He can give the court his own name and the place where he wants to gather. While he waits for a reply, neighbors keep knocking to ask when they can come. By evening you could pick out half of them by the way they knock. His is the only name on the letter.', source: 'McMullin, pp. 288–91 and p. 290 n. 43, on sponsorship and the 865 restriction.', delta: [-1, 2] },
      folklore: { action: 'Listen for what people carried home from the garden', scene: 'A child taps the drumbeat on your sleeve. You try it on the table and get the last beat wrong. She takes your hand and shows you again. A neighbor listening at the door could carry that much of the rite home tonight. To call a crowd together, he’d still have to ask.', source: 'Nihon sandai jitsuroku, Jōgan 5/5/20, pp. 112–13, on performances. McMullin, pp. 289–90 and p. 290 n. 43.', delta: [2, -1] }
    }
  }
];
